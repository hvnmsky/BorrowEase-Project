using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BorrowEase
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            ShowLoginSection();
        }

        // Show the Login form
        private void ShowLoginSection()
        {
            pnlLoginSection.Visible = true;
            pnlSignupSection.Visible = false;

            btnShowLogin.BackColor = Color.FromArgb(30, 60, 100);
            btnShowSignup.BackColor = Color.LightGray;
        }

        // Show the Sign Up form
        private void ShowSignupSection()
        {
            pnlLoginSection.Visible = false;
            pnlSignupSection.Visible = true;

            btnShowLogin.BackColor = Color.LightGray;
            btnShowSignup.BackColor = Color.FromArgb(30, 60, 100);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnShowLogin_Click(object sender, EventArgs e)
        {
            ShowLoginSection();
        }

        private void btnShowSignup_Click(object sender, EventArgs e)
        {
            ShowSignupSection();
        }
    }
}
