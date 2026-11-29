namespace BorrowEase
{
    partial class AddEquipmentForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlEquipmentDetails = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            numQuantity = new NumericUpDown();
            lblQuantity = new Label();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            txtEquipmentName = new TextBox();
            lblEquipmentName = new Label();
            lblSectionTitle = new Label();
            pnlEquipmentDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateGray;
            lblTitle.Location = new Point(30, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Equipment";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(33, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(700, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Register new equipment to the BorrowEase inventory.";
            // 
            // pnlEquipmentDetails
            // 
            pnlEquipmentDetails.BackColor = Color.White;
            pnlEquipmentDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlEquipmentDetails.Controls.Add(btnSave);
            pnlEquipmentDetails.Controls.Add(btnCancel);
            pnlEquipmentDetails.Controls.Add(cmbStatus);
            pnlEquipmentDetails.Controls.Add(lblStatus);
            pnlEquipmentDetails.Controls.Add(numQuantity);
            pnlEquipmentDetails.Controls.Add(lblQuantity);
            pnlEquipmentDetails.Controls.Add(cmbCategory);
            pnlEquipmentDetails.Controls.Add(lblCategory);
            pnlEquipmentDetails.Controls.Add(txtEquipmentName);
            pnlEquipmentDetails.Controls.Add(lblEquipmentName);
            pnlEquipmentDetails.Controls.Add(lblSectionTitle);
            pnlEquipmentDetails.Location = new Point(30, 125);
            pnlEquipmentDetails.Name = "pnlEquipmentDetails";
            pnlEquipmentDetails.Size = new Size(1022, 524);
            pnlEquipmentDetails.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 107, 170);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(835, 450);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 45);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Equipment";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(230, 233, 237);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(51, 51, 51);
            btnCancel.Location = new Point(685, 450);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 45);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.White;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.ForeColor = Color.FromArgb(51, 51, 51);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(30, 300);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(520, 23);
            cmbStatus.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(51, 51, 51);
            lblStatus.Location = new Point(30, 270);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(400, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(610, 200);
            numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(389, 23);
            numQuantity.TabIndex = 6;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQuantity
            // 
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.ForeColor = Color.FromArgb(51, 51, 51);
            lblQuantity.Location = new Point(610, 170);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(400, 25);
            lblQuantity.TabIndex = 5;
            lblQuantity.Text = "Quantity";
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.White;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.ForeColor = Color.FromArgb(51, 51, 51);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(30, 200);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(520, 23);
            cmbCategory.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.ForeColor = Color.FromArgb(51, 51, 51);
            lblCategory.Location = new Point(30, 170);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(400, 25);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category";
            // 
            // txtEquipmentName
            // 
            txtEquipmentName.BackColor = Color.White;
            txtEquipmentName.ForeColor = Color.FromArgb(51, 51, 51);
            txtEquipmentName.Location = new Point(30, 105);
            txtEquipmentName.Name = "txtEquipmentName";
            txtEquipmentName.Size = new Size(952, 23);
            txtEquipmentName.TabIndex = 2;
            // 
            // lblEquipmentName
            // 
            lblEquipmentName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipmentName.ForeColor = Color.FromArgb(51, 51, 51);
            lblEquipmentName.Location = new Point(30, 75);
            lblEquipmentName.Name = "lblEquipmentName";
            lblEquipmentName.Size = new Size(400, 25);
            lblEquipmentName.TabIndex = 1;
            lblEquipmentName.Text = "Equipment Name";
            // 
            // lblSectionTitle
            // 
            lblSectionTitle.BackColor = Color.Transparent;
            lblSectionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionTitle.ForeColor = Color.DarkSlateGray;
            lblSectionTitle.Location = new Point(30, 25);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Size = new Size(400, 30);
            lblSectionTitle.TabIndex = 0;
            lblSectionTitle.Text = "Equipment Information";
            // 
            // AddEquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1084, 661);
            Controls.Add(pnlEquipmentDetails);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEquipmentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BorrowEase - Add Equipment";
            pnlEquipmentDetails.ResumeLayout(false);
            pnlEquipmentDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlEquipmentDetails;
        private TextBox txtEquipmentName;
        private Label lblEquipmentName;
        private Label lblSectionTitle;
        private ComboBox cmbCategory;
        private Label lblCategory;
        private NumericUpDown numQuantity;
        private Label lblQuantity;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnCancel;
        private Button btnSave;
    }
}