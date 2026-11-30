namespace BorrowEase
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlBrand = new Panel();
            lblBrandTagline = new Label();
            lblBrandSubtitle = new Label();
            lblBrandName = new Label();
            pnlAuthentication = new Panel();
            pnlLoginSection = new Panel();
            btnSignIn = new Button();
            cmbLoginRole = new ComboBox();
            lblLoginRole = new Label();
            lnkForgotPassword = new LinkLabel();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            pnlSignupSection = new Panel();
            btnCreateAccount = new Button();
            chkSignupShowPassword = new CheckBox();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtSignupPassword = new TextBox();
            lblSignupPassword = new Label();
            cmbSignupRole = new ComboBox();
            lblSignupRole = new Label();
            txtSignupUsername = new TextBox();
            lblSignupUsername = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            btnShowSignup = new Button();
            btnShowLogin = new Button();
            lblAuthDescription = new Label();
            lblWelcome = new Label();
            pnlBrand.SuspendLayout();
            pnlAuthentication.SuspendLayout();
            pnlLoginSection.SuspendLayout();
            pnlSignupSection.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(22, 45, 73);
            pnlBrand.Controls.Add(lblBrandTagline);
            pnlBrand.Controls.Add(lblBrandSubtitle);
            pnlBrand.Controls.Add(lblBrandName);
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Margin = new Padding(3, 4, 3, 4);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(503, 1151);
            pnlBrand.TabIndex = 0;
            // 
            // lblBrandTagline
            // 
            lblBrandTagline.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBrandTagline.ForeColor = Color.White;
            lblBrandTagline.Location = new Point(63, 624);
            lblBrandTagline.Name = "lblBrandTagline";
            lblBrandTagline.Size = new Size(377, 87);
            lblBrandTagline.TabIndex = 2;
            lblBrandTagline.Text = "Manage your equipment. Simplify your borrowing.";
            lblBrandTagline.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrandSubtitle
            // 
            lblBrandSubtitle.BackColor = Color.Transparent;
            lblBrandSubtitle.ForeColor = Color.White;
            lblBrandSubtitle.Location = new Point(63, 484);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(377, 40);
            lblBrandSubtitle.TabIndex = 1;
            lblBrandSubtitle.Text = "EQUIPMENT MANAGEMENT SYSTEM";
            lblBrandSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrandName
            // 
            lblBrandName.BackColor = Color.Transparent;
            lblBrandName.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(86, 397);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(347, 80);
            lblBrandName.TabIndex = 0;
            lblBrandName.Text = "BorrowEase";
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter;
            lblBrandName.Click += lblBrandName_Click;
            // 
            // pnlAuthentication
            // 
            pnlAuthentication.BackColor = Color.FromArgb(244, 246, 250);
            pnlAuthentication.Controls.Add(pnlLoginSection);
            pnlAuthentication.Controls.Add(pnlSignupSection);
            pnlAuthentication.Controls.Add(btnShowSignup);
            pnlAuthentication.Controls.Add(btnShowLogin);
            pnlAuthentication.Controls.Add(lblAuthDescription);
            pnlAuthentication.Controls.Add(lblWelcome);
            pnlAuthentication.Location = new Point(503, 0);
            pnlAuthentication.Margin = new Padding(3, 4, 3, 4);
            pnlAuthentication.Name = "pnlAuthentication";
            pnlAuthentication.Size = new Size(944, 1147);
            pnlAuthentication.TabIndex = 1;
            // 
            // pnlLoginSection
            // 
            pnlLoginSection.Controls.Add(btnSignIn);
            pnlLoginSection.Controls.Add(cmbLoginRole);
            pnlLoginSection.Controls.Add(lblLoginRole);
            pnlLoginSection.Controls.Add(lnkForgotPassword);
            pnlLoginSection.Controls.Add(chkShowPassword);
            pnlLoginSection.Controls.Add(txtPassword);
            pnlLoginSection.Controls.Add(lblPassword);
            pnlLoginSection.Controls.Add(txtUsername);
            pnlLoginSection.Controls.Add(lblUsername);
            pnlLoginSection.Location = new Point(134, 444);
            pnlLoginSection.Margin = new Padding(3, 4, 3, 4);
            pnlLoginSection.Name = "pnlLoginSection";
            pnlLoginSection.Size = new Size(674, 560);
            pnlLoginSection.TabIndex = 4;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(40, 107, 170);
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(40, 413);
            btnSignIn.Margin = new Padding(3, 4, 3, 4);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(583, 64);
            btnSignIn.TabIndex = 8;
            btnSignIn.Text = "SIGN IN";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // cmbLoginRole
            // 
            cmbLoginRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoginRole.FormattingEnabled = true;
            cmbLoginRole.Items.AddRange(new object[] { "Admin", "Staff", "Borrower" });
            cmbLoginRole.Location = new Point(34, 317);
            cmbLoginRole.Margin = new Padding(3, 4, 3, 4);
            cmbLoginRole.Name = "cmbLoginRole";
            cmbLoginRole.Size = new Size(582, 28);
            cmbLoginRole.TabIndex = 7;
            // 
            // lblLoginRole
            // 
            lblLoginRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginRole.ForeColor = Color.FromArgb(22, 45, 73);
            lblLoginRole.Location = new Point(34, 280);
            lblLoginRole.Name = "lblLoginRole";
            lblLoginRole.Size = new Size(583, 33);
            lblLoginRole.TabIndex = 6;
            lblLoginRole.Text = "Account Type";
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.LinkColor = Color.FromArgb(40, 107, 170);
            lnkForgotPassword.Location = new Point(457, 220);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(166, 33);
            lnkForgotPassword.TabIndex = 5;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot Password?";
            lnkForgotPassword.TextAlign = ContentAlignment.MiddleRight;
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
            // 
            // chkShowPassword
            // 
            chkShowPassword.BackColor = Color.Transparent;
            chkShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            chkShowPassword.Location = new Point(34, 220);
            chkShowPassword.Margin = new Padding(3, 4, 3, 4);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(171, 33);
            chkShowPassword.TabIndex = 4;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = false;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(34, 157);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(583, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(22, 45, 73);
            lblPassword.Location = new Point(34, 120);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(583, 33);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(34, 51);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(583, 27);
            txtUsername.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(22, 45, 73);
            lblUsername.Location = new Point(34, 13);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(583, 33);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // pnlSignupSection
            // 
            pnlSignupSection.Controls.Add(btnCreateAccount);
            pnlSignupSection.Controls.Add(chkSignupShowPassword);
            pnlSignupSection.Controls.Add(txtConfirmPassword);
            pnlSignupSection.Controls.Add(lblConfirmPassword);
            pnlSignupSection.Controls.Add(txtSignupPassword);
            pnlSignupSection.Controls.Add(lblSignupPassword);
            pnlSignupSection.Controls.Add(cmbSignupRole);
            pnlSignupSection.Controls.Add(lblSignupRole);
            pnlSignupSection.Controls.Add(txtSignupUsername);
            pnlSignupSection.Controls.Add(lblSignupUsername);
            pnlSignupSection.Controls.Add(txtFullName);
            pnlSignupSection.Controls.Add(lblFullName);
            pnlSignupSection.Location = new Point(136, 444);
            pnlSignupSection.Margin = new Padding(3, 4, 3, 4);
            pnlSignupSection.Name = "pnlSignupSection";
            pnlSignupSection.Size = new Size(674, 560);
            pnlSignupSection.TabIndex = 5;
            pnlSignupSection.Visible = false;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.BackColor = Color.FromArgb(40, 107, 170);
            btnCreateAccount.Cursor = Cursors.Hand;
            btnCreateAccount.FlatAppearance.BorderSize = 0;
            btnCreateAccount.FlatStyle = FlatStyle.Flat;
            btnCreateAccount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.Location = new Point(213, 475);
            btnCreateAccount.Margin = new Padding(3, 4, 3, 4);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(438, 60);
            btnCreateAccount.TabIndex = 11;
            btnCreateAccount.Text = "CREATE ACCOUNT";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // chkSignupShowPassword
            // 
            chkSignupShowPassword.Location = new Point(34, 467);
            chkSignupShowPassword.Margin = new Padding(3, 4, 3, 4);
            chkSignupShowPassword.Name = "chkSignupShowPassword";
            chkSignupShowPassword.Size = new Size(171, 33);
            chkSignupShowPassword.TabIndex = 10;
            chkSignupShowPassword.Text = "Show Password";
            chkSignupShowPassword.UseVisualStyleBackColor = true;
            chkSignupShowPassword.CheckedChanged += chkSignupShowPassword_CheckedChanged;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(34, 420);
            txtConfirmPassword.Margin = new Padding(3, 4, 3, 4);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(582, 27);
            txtConfirmPassword.TabIndex = 9;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.Location = new Point(34, 387);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(583, 33);
            lblConfirmPassword.TabIndex = 8;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtSignupPassword
            // 
            txtSignupPassword.Location = new Point(34, 333);
            txtSignupPassword.Margin = new Padding(3, 4, 3, 4);
            txtSignupPassword.Name = "txtSignupPassword";
            txtSignupPassword.Size = new Size(582, 27);
            txtSignupPassword.TabIndex = 7;
            txtSignupPassword.UseSystemPasswordChar = true;
            // 
            // lblSignupPassword
            // 
            lblSignupPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignupPassword.Location = new Point(34, 293);
            lblSignupPassword.Name = "lblSignupPassword";
            lblSignupPassword.Size = new Size(583, 33);
            lblSignupPassword.TabIndex = 6;
            lblSignupPassword.Text = "Password:";
            // 
            // cmbSignupRole
            // 
            cmbSignupRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSignupRole.FormattingEnabled = true;
            cmbSignupRole.Items.AddRange(new object[] { "Staff", "Borrower" });
            cmbSignupRole.Location = new Point(34, 240);
            cmbSignupRole.Margin = new Padding(3, 4, 3, 4);
            cmbSignupRole.Name = "cmbSignupRole";
            cmbSignupRole.Size = new Size(582, 28);
            cmbSignupRole.TabIndex = 5;
            // 
            // lblSignupRole
            // 
            lblSignupRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignupRole.Location = new Point(34, 200);
            lblSignupRole.Name = "lblSignupRole";
            lblSignupRole.Size = new Size(583, 33);
            lblSignupRole.TabIndex = 4;
            lblSignupRole.Text = "Account Type:";
            // 
            // txtSignupUsername
            // 
            txtSignupUsername.Location = new Point(34, 147);
            txtSignupUsername.Margin = new Padding(3, 4, 3, 4);
            txtSignupUsername.Name = "txtSignupUsername";
            txtSignupUsername.Size = new Size(582, 27);
            txtSignupUsername.TabIndex = 3;
            // 
            // lblSignupUsername
            // 
            lblSignupUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignupUsername.Location = new Point(34, 107);
            lblSignupUsername.Name = "lblSignupUsername";
            lblSignupUsername.Size = new Size(583, 33);
            lblSignupUsername.TabIndex = 2;
            lblSignupUsername.Text = "Username:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(34, 53);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(582, 27);
            txtFullName.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(34, 13);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(583, 33);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Full Name:";
            // 
            // btnShowSignup
            // 
            btnShowSignup.BackColor = Color.FromArgb(225, 232, 240);
            btnShowSignup.Cursor = Cursors.Hand;
            btnShowSignup.FlatAppearance.BorderSize = 0;
            btnShowSignup.FlatStyle = FlatStyle.Flat;
            btnShowSignup.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowSignup.ForeColor = Color.FromArgb(22, 45, 73);
            btnShowSignup.Location = new Point(479, 284);
            btnShowSignup.Margin = new Padding(3, 4, 3, 4);
            btnShowSignup.Name = "btnShowSignup";
            btnShowSignup.Size = new Size(286, 60);
            btnShowSignup.TabIndex = 3;
            btnShowSignup.Text = "SIGN UP";
            btnShowSignup.UseVisualStyleBackColor = false;
            btnShowSignup.Click += btnShowSignup_Click;
            // 
            // btnShowLogin
            // 
            btnShowLogin.BackColor = Color.FromArgb(40, 107, 170);
            btnShowLogin.Cursor = Cursors.Hand;
            btnShowLogin.FlatAppearance.BorderSize = 0;
            btnShowLogin.FlatStyle = FlatStyle.Flat;
            btnShowLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowLogin.ForeColor = Color.White;
            btnShowLogin.Location = new Point(182, 284);
            btnShowLogin.Margin = new Padding(3, 4, 3, 4);
            btnShowLogin.Name = "btnShowLogin";
            btnShowLogin.Size = new Size(286, 60);
            btnShowLogin.TabIndex = 2;
            btnShowLogin.Text = "LOGIN";
            btnShowLogin.UseVisualStyleBackColor = false;
            btnShowLogin.Click += btnShowLogin_Click;
            // 
            // lblAuthDescription
            // 
            lblAuthDescription.BackColor = Color.Transparent;
            lblAuthDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblAuthDescription.Location = new Point(185, 211);
            lblAuthDescription.Name = "lblAuthDescription";
            lblAuthDescription.Size = new Size(606, 40);
            lblAuthDescription.TabIndex = 1;
            lblAuthDescription.Text = "Please sign in or create an account to continue.";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(22, 45, 73);
            lblWelcome.Location = new Point(182, 137);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(606, 67);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to BorrowEase!";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1445, 1055);
            Controls.Add(pnlAuthentication);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BorrowEase - Login";
            Load += LoginForm_Load;
            pnlBrand.ResumeLayout(false);
            pnlAuthentication.ResumeLayout(false);
            pnlLoginSection.ResumeLayout(false);
            pnlLoginSection.PerformLayout();
            pnlSignupSection.ResumeLayout(false);
            pnlSignupSection.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private Panel pnlAuthentication;
        private Label lblBrandName;
        private Label lblBrandSubtitle;
        private Label lblBrandTagline;
        private Button btnShowLogin;
        private Label lblAuthDescription;
        private Label lblWelcome;
        private Button btnShowSignup;
        private Panel pnlLoginSection;
        private Label lblUsername;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsername;
        private CheckBox chkShowPassword;
        private LinkLabel lnkForgotPassword;
        private Button btnSignIn;
        private ComboBox cmbLoginRole;
        private Label lblLoginRole;
        private Panel pnlSignupSection;
        private Button btnCreateAccount;
        private CheckBox chkSignupShowPassword;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtSignupPassword;
        private Label lblSignupPassword;
        private ComboBox cmbSignupRole;
        private Label lblSignupRole;
        private TextBox txtSignupUsername;
        private Label lblSignupUsername;
        private TextBox txtFullName;
        private Label lblFullName;
    }
}