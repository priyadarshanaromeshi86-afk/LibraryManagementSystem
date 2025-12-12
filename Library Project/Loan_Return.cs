using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library_Project
{
    public partial class Loan_Return : Form
    {

        private DataTable availableBooks;
        private DataTable borrowedBooks;


        public Loan_Return()
        {
            InitializeComponent();
            LoadData();

            // Add selection change events
            cmbUsers.SelectedIndexChanged += (s, e) => DisplayUserLoans();
            comboBox2.SelectedIndexChanged += (s, e) => DisplayUserLoans();
        }

        private void LoadData()
        {
            LoadUsers();
            LoadCopies();
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    string query = "SELECT UserID, FullName FROM users";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable userTable = new DataTable();
                    adapter.Fill(userTable);

                    // Set up both user dropdown lists
                    cmbUsers.DisplayMember = "FullName";
                    cmbUsers.ValueMember = "UserID";
                    cmbUsers.DataSource = userTable;

                    // Clone the DataTable for the second combobox
                    DataTable secondTable = userTable.Copy();
                    comboBox2.DisplayMember = "FullName";
                    comboBox2.ValueMember = "UserID";
                    comboBox2.DataSource = secondTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}");
            }
        }

        private void LoadCopies()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    // Get available books for loaning
                    string availableQuery =
                        "SELECT c.CopyID, c.CopyStatus, b.Title " +
                        "FROM Copies c JOIN Books b ON c.BookID = b.BookID " +
                        "WHERE c.CopyStatus = 'Available' AND b.ReferenceOnly = 0";

                    SqlDataAdapter availableAdapter = new SqlDataAdapter(availableQuery, connection);
                    availableBooks = new DataTable();
                    availableAdapter.Fill(availableBooks);

                    availableBooks.Columns.Add("Display", typeof(string), "CopyID + ' - ' + Title");
                    cmbCopyNumbers.DisplayMember = "Display";
                    cmbCopyNumbers.ValueMember = "CopyID";
                    cmbCopyNumbers.DataSource = availableBooks;

                    // Get borrowed books for returns
                    string borrowedQuery =
                        "SELECT c.CopyID, c.CopyStatus, b.Title, c.BorrowerID " +
                        "FROM Copies c JOIN Books b ON c.BookID = b.BookID " +
                        "WHERE c.CopyStatus = 'Borrowed'";

                    SqlDataAdapter borrowedAdapter = new SqlDataAdapter(borrowedQuery, connection);
                    borrowedBooks = new DataTable();
                    borrowedAdapter.Fill(borrowedBooks);

                    borrowedBooks.Columns.Add("Display", typeof(string), " CopyID + '  -  ' +  Title  ");
                    returnCombo.DisplayMember = "Display";
                    returnCombo.ValueMember = "CopyID";

                    // Don't set DataSource yet - will be filtered by user selection
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}");
            }
        }

        private void DisplayUserLoans()
        {
            try
            {
                if (cmbUsers.SelectedValue == null) return;

                int userID = Convert.ToInt32(cmbUsers.SelectedValue);

                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    string query =
                        "SELECT c.CopyID, b.Title, l.LoanDate, l.ReturnDueDate, " +
                        "CASE WHEN l.ReturnDueDate < GETDATE() THEN 'Overdue' ELSE 'Active' END AS Status " +
                        "FROM Loans l " +
                        "JOIN Copies c ON l.CopyID = c.CopyID " +
                        "JOIN Books b ON c.BookID = b.BookID " +
                        "WHERE l.UserID = @UserID";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserID", userID);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable userLoans = new DataTable();
                    adapter.Fill(userLoans);

                    dgvBorrowedBooks.DataSource = userLoans;

                    // Filter return books dropdown to show only books borrowed by this user
                    DataView borrowedView = new DataView(borrowedBooks);
                    borrowedView.RowFilter = $"BorrowerID = {userID}";
                    returnCombo.DataSource = borrowedView.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying loans: {ex.Message}");
            }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null || returnCombo.SelectedValue == null)
            {
                MessageBox.Show("Please select both a user and a book to return.");
                return;
            }

            int userID = Convert.ToInt32(comboBox2.SelectedValue);
            string copyID = returnCombo.SelectedValue.ToString();

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Check if book is reserved by another user
                            string reservationQuery =
                                "SELECT TOP 1 r.UserID, u.FullName FROM Reservations r " +
                                "JOIN Books b ON r.BookID = b.BookID " +
                                "JOIN Copies c ON b.BookID = c.BookID " +
                                "JOIN users u ON r.UserID = u.UserID " +
                                "WHERE c.CopyID = @CopyID " +
                                "ORDER BY r.ReservationDate, r.ReservationTime";

                            SqlCommand reservationCommand = new SqlCommand(reservationQuery, connection, transaction);
                            reservationCommand.Parameters.AddWithValue("@CopyID", copyID);

                            using (SqlDataReader reader = reservationCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int reserverID = reader.GetInt32(0);
                                    string reserverName = reader.GetString(1);

                                    MessageBox.Show($"This book is reserved by {reserverName}. " +
                                        $"Please set aside for pickup.");
                                }
                            }

                            // Delete the loan record
                            string deleteLoanQuery = "DELETE FROM Loans WHERE UserID = @UserID AND CopyID = @CopyID";
                            SqlCommand deleteLoanCommand = new SqlCommand(deleteLoanQuery, connection, transaction);
                            deleteLoanCommand.Parameters.AddWithValue("@UserID", userID);
                            deleteLoanCommand.Parameters.AddWithValue("@CopyID", copyID);
                            deleteLoanCommand.ExecuteNonQuery();

                            // Update copy status
                            string updateCopyQuery =
                                "UPDATE Copies SET CopyStatus = 'Available', BorrowerID = NULL " +
                                "WHERE CopyID = @CopyID";

                            SqlCommand updateCopyCommand = new SqlCommand(updateCopyQuery, connection, transaction);
                            updateCopyCommand.Parameters.AddWithValue("@CopyID", copyID);
                            updateCopyCommand.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Book returned successfully.");

                            // Refresh data
                            LoadData();
                            DisplayUserLoans();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning book: {ex.Message}");
            }
        }

        private void LoanBook_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedValue == null || cmbCopyNumbers.SelectedValue == null)
            {
                MessageBox.Show("Please select both a user and a book.");
                return;
            }

            int userID = Convert.ToInt32(cmbUsers.SelectedValue);
            string copyID = cmbCopyNumbers.SelectedValue.ToString();

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();

                    // Check if user has 5 or more books already
                    string checkQuery = "SELECT COUNT(*) FROM Loans WHERE UserID = @UserID";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@UserID", userID);

                    int bookCount = (int)checkCommand.ExecuteScalar();
                    if (bookCount >= 5)
                    {
                        MessageBox.Show("This user has already borrowed the maximum of 5 books.");
                        return;
                    }

                    // Begin transaction
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Insert loan record
                            string loanQuery =
                                "INSERT INTO Loans (UserID, CopyID, LoanDate, ReturnDueDate) " +
                                "VALUES (@UserID, @CopyID, @LoanDate, @ReturnDueDate)";

                            SqlCommand loanCommand = new SqlCommand(loanQuery, connection, transaction);
                            loanCommand.Parameters.AddWithValue("@UserID", userID);
                            loanCommand.Parameters.AddWithValue("@CopyID", copyID);
                            loanCommand.Parameters.AddWithValue("@LoanDate", DateTime.Today);
                            loanCommand.Parameters.AddWithValue("@ReturnDueDate", DateTime.Today.AddDays(14));
                            loanCommand.ExecuteNonQuery();

                            // Update copy status
                            string updateQuery =
                                "UPDATE Copies SET CopyStatus = 'Borrowed', BorrowerID = @UserID " +
                                "WHERE CopyID = @CopyID";

                            SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction);
                            updateCommand.Parameters.AddWithValue("@UserID", userID);
                            updateCommand.Parameters.AddWithValue("@CopyID", copyID);
                            updateCommand.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Book loaned successfully. Return date: " +
                                DateTime.Today.AddDays(14).ToShortDateString());

                            // Refresh data
                            LoadData();
                            DisplayUserLoans();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loaning book: {ex.Message}");
            }
        }

        private void Home_Click(object sender, EventArgs e)
        {
            new Main_Dashboard().Show();
            this.Hide();
        }


    }
}
