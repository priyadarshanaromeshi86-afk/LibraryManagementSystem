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
    public partial class BookInquiry : Form
    {
        public BookInquiry()
        {
            InitializeComponent();
        }

        private void Search_Click(object sender, EventArgs e)
        {
            PerformInquiry(txtSearchCriteria.Text);
        }

        private void PerformInquiry(string searchCriteria)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetSqlConnection())
                {
                    string query = "SELECT BookID, ClassificationCode, Title, Publisher, ISBN, Genre, " +
                                  "CASE WHEN ReferenceOnly = 1 THEN 'Yes' ELSE 'No' END AS ReferenceOnly " +
                                  "FROM Books " +
                                  "WHERE BookID LIKE @Search OR Title LIKE @Search OR Publisher LIKE @Search";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Search", "%" + searchCriteria + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridViewBooks.DataSource = dataTable;

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No books found matching your search.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message);
            }
        }

        private void Home_Click(object sender, EventArgs e)
        {
            new Main_Dashboard().Show();
            this.Hide();
        }
    }
}
