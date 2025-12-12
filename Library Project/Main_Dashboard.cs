using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Windows.Forms;


namespace Library_Project
{
    public partial class Main_Dashboard : Form
    {
        public Main_Dashboard()
        {
            InitializeComponent();
        }


        //Main FUnction for use ther navigate to other forms
        private void NavigateToForm(Form targetForm)
        {
            targetForm.Show();
            this.Hide();
        }

        //Button Click Events to navigate to  Boook Registration
        private void BookRegistration_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Book_Register());
        }


        //Button Click Events to navigate to Loan and Return
        private void LoanandReturn_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Loan_Return());
        }

        //Button Click Events to navigate to Book Inquiry
        private void Book_Inquary_Click(object sender, EventArgs e)
        {
            NavigateToForm(new BookInquiry());
        }

        //Button Click Events to navigate to Reserve Books
        private void Reserve_Books_Click(object sender, EventArgs e)
        {
            NavigateToForm(new Researvation());
        }

        //Button Click Events to navigate to Member Registration
        private void Memberregister_Click(object sender, EventArgs e)
        {
            NavigateToForm(new User_Register());
        }

    }
}
