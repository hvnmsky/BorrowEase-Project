
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BorrowEase
{
    public partial class LoginForm : Form
    {
        // Temporary accounts stored only while the application is running
        private static Dictionary<string, string> borrowerAccounts =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase
            );

        // Temporary Admin credentials
        private const string AdminUsername = "admin";
        private const string AdminPassword = "Admin123!";

        public LoginForm()
        {
            InitializeComponent();
            ShowLoginSection();
        }

        // Show or hide login password
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        // Show or hide signup password and confirm password
        private void chkSignupShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtSignupPassword.UseSystemPasswordChar =
                !chkSignupShowPassword.Checked;

            txtConfirmPassword.UseSystemPasswordChar =
                !chkSignupShowPassword.Checked;
        }

        // Show Login section
        private void ShowLoginSection()
        {
            pnlLoginSection.Visible = true;
            pnlSignupSection.Visible = false;

            btnShowLogin.BackColor = Color.FromArgb(30, 60, 100);
            btnShowLogin.ForeColor = Color.White;

            btnShowSignup.BackColor = Color.LightGray;
            btnShowSignup.ForeColor = Color.FromArgb(22, 45, 73);
        }

        // Show Signup section
        private void ShowSignupSection()
        {
            pnlLoginSection.Visible = false;
            pnlSignupSection.Visible = true;

            btnShowLogin.BackColor = Color.LightGray;
            btnShowLogin.ForeColor = Color.FromArgb(22, 45, 73);

            btnShowSignup.BackColor = Color.FromArgb(30, 60, 100);
            btnShowSignup.ForeColor = Color.White;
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

        // LOGIN
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Check temporary Admin account
            if (username.Equals(
                    AdminUsername,
                    StringComparison.OrdinalIgnoreCase) &&
                password == AdminPassword)
            {
                MessageBox.Show(
                    "Welcome, Administrator!",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                OpenAdminDashboard();
                return;
            }

            // Check temporarily registered Borrower accounts
            if (borrowerAccounts.TryGetValue(username, out string savedPassword)
                && password == savedPassword)
            {
                MessageBox.Show(
                    "Your Borrower account login is successful. " +
                    "The Borrower Dashboard has not been created yet.",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            MessageBox.Show(
                "Invalid username or password.",
                "Login Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        // OPEN ADMIN DASHBOARD
        private void OpenAdminDashboard()
        {
            MainForm adminDashboard = new MainForm();

            // Return to this LoginForm when the Admin Dashboard closes
            adminDashboard.FormClosed += (sender, e) =>
            {
                this.Show();

                txtPassword.Clear();
                txtUsername.Clear();

                ShowLoginSection();
            };

            this.Hide();
            adminDashboard.Show();
        }

        // SIGN UP
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtSignupUsername.Text.Trim();
            string password = txtSignupPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (username.Equals(
                AdminUsername,
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "This username is reserved for the Administrator.",
                    "Username Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Your password and confirmation password do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (borrowerAccounts.ContainsKey(username))
            {
                MessageBox.Show(
                    "This username is already registered.",
                    "Username Already Exists",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Save temporary Borrower account
            borrowerAccounts.Add(username, password);

            MessageBox.Show(
                "Your Borrower account has been registered successfully!\n\n" +
                "You can now log in using your username and password.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Clear registration fields
            txtSignupUsername.Clear();
            txtSignupPassword.Clear();
            txtConfirmPassword.Clear();

            // Return to Login section
            txtUsername.Text = username;
            txtPassword.Clear();

            ShowLoginSection();
        }

        // FORGOT PASSWORD
        private void lnkForgotPassword_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Password recovery functionality will be added next.",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
