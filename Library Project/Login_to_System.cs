using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Project
{
    public partial class Login_to_System : Form
    {

        private const string DefaultUsername = "admin";
        private const string DefaultPassword = "1234";
        public Login_to_System()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, EventArgs e)
        {
            // Check if credentials match
            if (txtUsername.Text == DefaultUsername && txtPassword.Text == DefaultPassword)
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open dashboard and hide login form
                new Main_Dashboard().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Enter \"123\" and \"1\" for login.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
