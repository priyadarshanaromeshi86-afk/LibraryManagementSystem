using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Project
{
    public partial class Book_Register : Form
    {
        public Book_Register()
        {
            InitializeComponent();
        }

        private void BookRegister_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtClassification.Text) || txtClassification.Text.Length != 1)
            {
                MessageBox.Show("Classification must be a single character.", "Validation Error");
                return;
            }

            if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtPublisher.Text))
            {
                MessageBox.Show("Title and Publisher are required.", "Validation Error");
                return;
            }

            int copies;
            if (!int.TryParse(txtCopies.Text, out copies) || copies < 1 || copies > 10)
            {
                MessageBox.Show("Number of copies must be between 1 and 10.", "Validation Error");
                return;
            }


            try
            {
                string bookID = GenerateBookID(txtClassification.Text);
                bool referenceOnly = chkReferenceOnly.Checked;

                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Insert book record
                            string query = "INSERT INTO Books (BookID, ClassificationCode, Title, Publisher, ISBN, Genre, ReferenceOnly) " +
                                          "VALUES (@BookID, @ClassificationCode, @Title, @Publisher, @ISBN, @Genre, @ReferenceOnly)";

                            SqlCommand command = new SqlCommand(query, connection, transaction);
                            command.Parameters.AddWithValue("@BookID", bookID);
                            command.Parameters.AddWithValue("@ClassificationCode", txtClassification.Text);
                            command.Parameters.AddWithValue("@Title", txtTitle.Text);
                            command.Parameters.AddWithValue("@Publisher", txtPublisher.Text);
                            command.Parameters.AddWithValue("@ISBN", txtISBN.Text);
                            command.Parameters.AddWithValue("@Genre", txtType.Text);
                            command.Parameters.AddWithValue("@ReferenceOnly", referenceOnly);
                            command.ExecuteNonQuery();

                            // Insert copy records
                            for (int i = 1; i <= Convert.ToInt32(txtCopies.Text); i++)
                            {
                                string copyID = $"{bookID}-{i}";
                                string status = referenceOnly ? "Reference" : "Available";

                                string copyQuery = "INSERT INTO Copies (CopyID, BookID, CopyStatus) VALUES (@CopyID, @BookID, @CopyStatus)";
                                SqlCommand copyCommand = new SqlCommand(copyQuery, connection, transaction);
                                copyCommand.Parameters.AddWithValue("@CopyID", copyID);
                                copyCommand.Parameters.AddWithValue("@BookID", bookID);
                                copyCommand.Parameters.AddWithValue("@CopyStatus", status);
                                copyCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Book and copies registered successfully!", "Success");

                            // Clear fields
                            txtClassification.Clear();
                            txtTitle.Clear();
                            txtPublisher.Clear();
                            txtType.Clear();
                            txtISBN.Clear();
                            txtCopies.Clear();
                            chkReferenceOnly.Checked = false;

                            LoadBooks();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Registration Failed");
            }
        }

        private string GenerateBookID(string classification)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT TOP 1 BookID FROM Books WHERE ClassificationCode = @Classification ORDER BY BookID DESC";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Classification", classification);

                    object result = command.ExecuteScalar();

                    int nextNumber = 1;
                    if (result != null && result != DBNull.Value)
                    {
                        string lastBookID = result.ToString();
                        if (lastBookID.Length > 1)
                        {
                            int.TryParse(lastBookID.Substring(1), out nextNumber);
                        }
                        nextNumber++;
                    }

                    return $"{classification}{nextNumber:0000}";
                }
            }
            catch
            {
                // Fallback if ID generation fails
                return $"{classification}0001";
            }
        }

        private void LoadBooks()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    string query = "SELECT b.BookID, b.ClassificationCode, b.Title, b.Publisher, b.ISBN, b.Genre, " +
                                  "CASE WHEN b.ReferenceOnly = 1 THEN 'Yes' ELSE 'No' END AS ReferenceOnly, " +
                                  "COUNT(c.CopyID) AS NumberOfCopies " +
                                  "FROM Books b LEFT JOIN Copies c ON b.BookID = c.BookID " +
                                  "GROUP BY b.BookID, b.ClassificationCode, b.Title, b.Publisher, b.ISBN, b.Genre, b.ReferenceOnly";

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dgvBooks.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Home_Click(object sender, EventArgs e)
        {
            Main_Dashboard dashBoard = new Main_Dashboard();
            dashBoard.Show();
            this.Hide();
        }
    }


}

