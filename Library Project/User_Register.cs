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
    public partial class User_Register : Form
    {
        public User_Register()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
            {
                try
                {
                    connection.Open();

                    Console.WriteLine("Database connection opened successfully.");

                    // Check if user number already exists
                    SqlCommand checkCommand = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserID = @UserID", connection);
                    checkCommand.Parameters.AddWithValue("@UserID", txtUserNumber.Text);

                    if ((int)checkCommand.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("User Number already exists. Please enter a unique User Number.");
                        return;
                    }

                    // Insert new user
                    SqlCommand insertCommand = new SqlCommand(
                        "INSERT INTO Users (UserID, FullName, NIC, HomeAddress, Gender, Email) VALUES (@UserID, @FullName, @NIC, @HomeAddress, @Gender, @Email)",
                        connection);

                    insertCommand.Parameters.AddWithValue("@UserID", txtUserNumber.Text);
                    insertCommand.Parameters.AddWithValue("@FullName", txtName.Text);
                    insertCommand.Parameters.AddWithValue("@NIC", txtNationalID.Text);
                    insertCommand.Parameters.AddWithValue("@HomeAddress", txtAddress.Text);
                    insertCommand.Parameters.AddWithValue("@Gender", comboGender.Text);
                    insertCommand.Parameters.AddWithValue("@Email", txtEmail.Text);

                    if (insertCommand.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("User added successfully.");
                        LoadUsers(); // Refresh the grid
                    }
                    else
                    {
                        MessageBox.Show("Failed to add the user.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding user: " + ex.Message);
                }
            }
        }


        private void LoadUsers()
        {
            using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
            {
                try
                {
                    connection.Open();
                    string query = "SELECT UserID, FullName, NIC, HomeAddress, Gender, Email FROM Users";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dgvUsers.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading users: " + ex.Message);
                }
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
