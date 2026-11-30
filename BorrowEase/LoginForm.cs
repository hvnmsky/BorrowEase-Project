using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BorrowEase
{
    public partial class LoginForm : Form
    {
        private static Dictionary<string, string> borrowerAccounts =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private const string AdminUsername = "admin";
        private const string AdminPassword = "Admin123!";

        public LoginForm()
        {
            InitializeComponent();

            lblBrandName.AutoSize = false;
            lblBrandName.Left = 0;
            lblBrandName.Width = lblBrandName.Parent?.Width ?? 420;
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter;

            ShowLoginSection();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void chkSignupShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtSignupPassword.UseSystemPasswordChar = !chkSignupShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkSignupShowPassword.Checked;
        }

        private void ShowLoginSection()
        {
            pnlLoginSection.Visible = true;
            pnlSignupSection.Visible = false;

            btnShowLogin.BackColor = Color.FromArgb(30, 60, 100);
            btnShowLogin.ForeColor = Color.White;

            btnShowSignup.BackColor = Color.LightGray;
            btnShowSignup.ForeColor = Color.FromArgb(22, 45, 73);
        }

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

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (username.Equals(AdminUsername, StringComparison.OrdinalIgnoreCase) && password == AdminPassword)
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

            if (borrowerAccounts.TryGetValue(username, out string? savedPassword) && password == savedPassword)
            {
                MessageBox.Show(
                    "Your Borrower account login is successful!\nYour profile is already synced with the Admin Borrowers Registry.",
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

        private void OpenAdminDashboard()
        {
            MainForm adminDashboard = new MainForm();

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

            if (username.Equals(AdminUsername, StringComparison.OrdinalIgnoreCase))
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

            borrowerAccounts.Add(username, password);

            int nextId = MainForm.SharedBorrowers.Count == 0
                ? 1
                : MainForm.SharedBorrowers.Max(b => b.BorrowerID) + 1;

            MainForm.SharedBorrowers.Add(new MainForm.BorrowerRecord
            {
                BorrowerID = nextId,
                BorrowerNumber = $"BRW-{202600 + nextId}",
                FullName = username,
                BorrowerType = "Student",
                DepartmentCourse = "Self-Registered",
                ContactNumber = "N/A",
                AccountStatus = "Active"
            });

            MessageBox.Show(
                "Your Borrower account has been registered successfully!\n" +
                "You are now listed in the Admin Borrowers Registry.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            txtSignupUsername.Clear();
            txtSignupPassword.Clear();
            txtConfirmPassword.Clear();

            txtUsername.Text = username;
            txtPassword.Clear();

            ShowLoginSection();
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Please contact the Administrator to reset your password.",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void lblBrandName_Click(object sender, EventArgs e)
        {
        }
    }
}