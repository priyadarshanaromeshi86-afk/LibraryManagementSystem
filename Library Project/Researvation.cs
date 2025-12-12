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

namespace Library_Project
{
    public partial class Researvation : Form
    {
        public Researvation()
        {
            InitializeComponent();
            LoadBooks();
            LoadUsers();
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (cboUsers.SelectedItem is UserItem selectedUser && cboBooks.SelectedItem is BookItem selectedBook)
            {
                ReserveBook(selectedUser.UserID, selectedBook.BookNumber);
                // Remove the reserved book from the list
                cboBooks.Items.Remove(selectedBook);
            }
            else
            {
                MessageBox.Show("Please select both a user and a book.");
            }
        }

        private void ReserveBook(int userID, string bookID)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Reservations (UserID, BookID, ReservationDate, ReservationTime) " +
                                  "VALUES (@UserID, @BookID, @Date, @Time)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@BookID", bookID);
                    command.Parameters.AddWithValue("@Date", DateTime.Now.Date);
                    command.Parameters.AddWithValue("@Time", DateTime.Now.TimeOfDay);

                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Book reserved successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Failed to reserve the book.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error making reservation: " + ex.Message);
            }
        }

        private void LoadBooks()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT BookID, Title FROM Books WHERE BookID NOT IN (SELECT BookID FROM Reservations)";
                    SqlCommand command = new SqlCommand(query, connection);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cboBooks.Items.Add(new BookItem(
                                reader.GetString(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT UserID, FullName FROM users";
                    SqlCommand command = new SqlCommand(query, connection);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cboUsers.Items.Add(new UserItem(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }



        public class BookItem
        {
            public string BookNumber { get; }
            public string Title { get; }

            public BookItem(string bookNumber, string title)
            {
                BookNumber = bookNumber;
                Title = title;
            }

            public override string ToString() => $"{BookNumber} - {Title}";
        }

        public class UserItem
        {
            public int UserID { get; }
            public string UserName { get; }

            public UserItem(int userID, string userName)
            {
                UserID = userID;
                UserName = userName;
            }

            public override string ToString() => $"{UserName}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Main_Dashboard dashBoard = new Main_Dashboard();
            dashBoard.Show();
            this.Hide();
        }
    }
}
