namespace BorrowEase
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblUserName = new Label();
            lblHeaderSubtitle = new Label();
            lblLogo = new Label();
            pnlSidebar = new Panel();
            btnHistory = new Button();
            btnReturns = new Button();
            btnBorrowers = new Button();
            btnEquipment = new Button();
            btnDashboard = new Button();
            lblMenuTitle = new Label();
            pnlContent = new Panel();
            pnlDashboardPage = new Panel();
            pnlRecentRecords = new Panel();
            dgvRecentRecords = new DataGridView();
            colBorrowID = new DataGridViewTextBoxColumn();
            colBorrower = new DataGridViewTextBoxColumn();
            colEquipment = new DataGridViewTextBoxColumn();
            colDateBorrowed = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblRecentRecordsTitle = new Label();
            pnlTotalEquipment = new Panel();
            lblTotalEquipmentDescription = new Label();
            lblTotalEquipmentCount = new Label();
            lblTotalEquipmentTitle = new Label();
            pnlAvailableEquipment = new Panel();
            lblAvailableDescription = new Label();
            lblAvailableCount = new Label();
            lblAvailableTitle = new Label();
            pnlBorrowedEquipment = new Panel();
            lblBorrowedDescription = new Label();
            lblBorrowedCount = new Label();
            lblBorrowedTitle = new Label();
            pnlOverdueEquipment = new Panel();
            lblOverdueDescription = new Label();
            lblOverdueCount = new Label();
            lblOverdueTitle = new Label();
            lblDashboardTitle = new Label();
            lblDashboardSubtitle = new Label();
            pnlEquipmentPage = new Panel();
            pnlEquipmentTable = new Panel();
            dgvEquipment = new DataGridView();
            colEquipmentID = new DataGridViewTextBoxColumn();
            colEquipmentName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colAvailable = new DataGridViewTextBoxColumn();
            colCondition = new DataGridViewTextBoxColumn();
            colEquipmentStatus = new DataGridViewTextBoxColumn();
            lblInventoryTitle = new Label();
            lblEquipmentSubtitle = new Label();
            lblEquipmentTitle = new Label();
            btnDeleteEquipment = new Button();
            btnEditEquipment = new Button();
            btnAddEquipment = new Button();
            btnSearchEquipment = new Button();
            txtSearchEquipment = new TextBox();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlDashboardPage.SuspendLayout();
            pnlRecentRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentRecords).BeginInit();
            pnlTotalEquipment.SuspendLayout();
            pnlAvailableEquipment.SuspendLayout();
            pnlBorrowedEquipment.SuspendLayout();
            pnlOverdueEquipment.SuspendLayout();
            pnlEquipmentPage.SuspendLayout();
            pnlEquipmentTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUserName);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1264, 75);
            pnlHeader.TabIndex = 0;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = Color.Transparent;
            lblUserName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(1090, 25);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(150, 25);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "Administrator";
            lblUserName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.BackColor = Color.Transparent;
            lblHeaderSubtitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblHeaderSubtitle.Location = new Point(195, 27);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(250, 25);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Equipment Management System";
            lblHeaderSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLogo
            // 
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.Location = new Point(30, 15);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(229, 40);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "BorrowEase";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            lblLogo.Click += label1_Click_1;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(21, 43, 68);
            pnlSidebar.Controls.Add(btnHistory);
            pnlSidebar.Controls.Add(btnReturns);
            pnlSidebar.Controls.Add(btnBorrowers);
            pnlSidebar.Controls.Add(btnEquipment);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblMenuTitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 75);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 787);
            pnlSidebar.TabIndex = 1;
            // 
            // btnHistory
            // 
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 65, 92);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.ForeColor = Color.White;
            btnHistory.ImageAlign = ContentAlignment.MiddleLeft;
            btnHistory.Location = new Point(20, 285);
            btnHistory.Name = "btnHistory";
            btnHistory.Padding = new Padding(15, 0, 0, 0);
            btnHistory.Size = new Size(190, 45);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "Search && History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = true;
            // 
            // btnReturns
            // 
            btnReturns.FlatAppearance.BorderSize = 0;
            btnReturns.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 65, 92);
            btnReturns.FlatStyle = FlatStyle.Flat;
            btnReturns.ForeColor = Color.White;
            btnReturns.ImageAlign = ContentAlignment.MiddleLeft;
            btnReturns.Location = new Point(20, 230);
            btnReturns.Name = "btnReturns";
            btnReturns.Padding = new Padding(15, 0, 0, 0);
            btnReturns.Size = new Size(190, 45);
            btnReturns.TabIndex = 4;
            btnReturns.Text = "Returns";
            btnReturns.TextAlign = ContentAlignment.MiddleLeft;
            btnReturns.UseVisualStyleBackColor = true;
            // 
            // btnBorrowers
            // 
            btnBorrowers.FlatAppearance.BorderSize = 0;
            btnBorrowers.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 65, 92);
            btnBorrowers.FlatStyle = FlatStyle.Flat;
            btnBorrowers.ForeColor = Color.White;
            btnBorrowers.Location = new Point(20, 175);
            btnBorrowers.Name = "btnBorrowers";
            btnBorrowers.Padding = new Padding(15, 0, 0, 0);
            btnBorrowers.Size = new Size(190, 45);
            btnBorrowers.TabIndex = 3;
            btnBorrowers.Text = "Borrowers && Borrow";
            btnBorrowers.TextAlign = ContentAlignment.MiddleLeft;
            btnBorrowers.UseVisualStyleBackColor = true;
            // 
            // btnEquipment
            // 
            btnEquipment.FlatAppearance.BorderSize = 0;
            btnEquipment.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 65, 92);
            btnEquipment.FlatStyle = FlatStyle.Flat;
            btnEquipment.ForeColor = Color.White;
            btnEquipment.Location = new Point(20, 120);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Padding = new Padding(15, 0, 0, 0);
            btnEquipment.Size = new Size(190, 45);
            btnEquipment.TabIndex = 2;
            btnEquipment.Text = "Equipment";
            btnEquipment.TextAlign = ContentAlignment.MiddleLeft;
            btnEquipment.UseVisualStyleBackColor = true;
            btnEquipment.Click += btnEquipment_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(38, 105, 170);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 119, 185);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(20, 65);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(15, 0, 0, 0);
            btnDashboard.Size = new Size(190, 45);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.BackColor = Color.Transparent;
            lblMenuTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenuTitle.ForeColor = Color.FromArgb(182, 196, 212);
            lblMenuTitle.Location = new Point(20, 25);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(190, 25);
            lblMenuTitle.TabIndex = 0;
            lblMenuTitle.Text = "MAIN MENU";
            lblMenuTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.Controls.Add(pnlEquipmentPage);
            pnlContent.Controls.Add(pnlDashboardPage);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 75);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1034, 787);
            pnlContent.TabIndex = 2;
            // 
            // pnlDashboardPage
            // 
            pnlDashboardPage.AutoScroll = true;
            pnlDashboardPage.Controls.Add(pnlRecentRecords);
            pnlDashboardPage.Controls.Add(pnlTotalEquipment);
            pnlDashboardPage.Controls.Add(pnlAvailableEquipment);
            pnlDashboardPage.Controls.Add(pnlBorrowedEquipment);
            pnlDashboardPage.Controls.Add(pnlOverdueEquipment);
            pnlDashboardPage.Controls.Add(lblDashboardTitle);
            pnlDashboardPage.Controls.Add(lblDashboardSubtitle);
            pnlDashboardPage.Dock = DockStyle.Fill;
            pnlDashboardPage.Location = new Point(0, 0);
            pnlDashboardPage.Name = "pnlDashboardPage";
            pnlDashboardPage.Size = new Size(1034, 787);
            pnlDashboardPage.TabIndex = 3;
            // 
            // pnlRecentRecords
            // 
            pnlRecentRecords.BackColor = Color.White;
            pnlRecentRecords.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentRecords.Controls.Add(dgvRecentRecords);
            pnlRecentRecords.Controls.Add(lblRecentRecordsTitle);
            pnlRecentRecords.Location = new Point(25, 280);
            pnlRecentRecords.Name = "pnlRecentRecords";
            pnlRecentRecords.Size = new Size(1000, 390);
            pnlRecentRecords.TabIndex = 6;
            // 
            // dgvRecentRecords
            // 
            dgvRecentRecords.AllowUserToAddRows = false;
            dgvRecentRecords.AllowUserToDeleteRows = false;
            dgvRecentRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentRecords.BackgroundColor = Color.White;
            dgvRecentRecords.BorderStyle = BorderStyle.None;
            dgvRecentRecords.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(235, 241, 248);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(35, 55, 80);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRecentRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvRecentRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentRecords.Columns.AddRange(new DataGridViewColumn[] { colBorrowID, colBorrower, colEquipment, colDateBorrowed, colDueDate, colStatus });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(45, 55, 70);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(225, 238, 250);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(30, 50, 75);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvRecentRecords.DefaultCellStyle = dataGridViewCellStyle4;
            dgvRecentRecords.GridColor = Color.FromArgb(230, 235, 240);
            dgvRecentRecords.Location = new Point(20, 60);
            dgvRecentRecords.MultiSelect = false;
            dgvRecentRecords.Name = "dgvRecentRecords";
            dgvRecentRecords.ReadOnly = true;
            dgvRecentRecords.RowHeadersVisible = false;
            dgvRecentRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentRecords.Size = new Size(960, 300);
            dgvRecentRecords.TabIndex = 1;
            // 
            // colBorrowID
            // 
            colBorrowID.DataPropertyName = "BorrowID";
            colBorrowID.FillWeight = 2.087144F;
            colBorrowID.HeaderText = "Borrow ID";
            colBorrowID.Name = "colBorrowID";
            colBorrowID.ReadOnly = true;
            // 
            // colBorrower
            // 
            colBorrower.DataPropertyName = "Borrower";
            colBorrower.FillWeight = 13.14128F;
            colBorrower.HeaderText = "Borrower";
            colBorrower.Name = "colBorrower";
            colBorrower.ReadOnly = true;
            // 
            // colEquipment
            // 
            colEquipment.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEquipment.DataPropertyName = "Equipment";
            colEquipment.FillWeight = 284.771576F;
            colEquipment.HeaderText = "Equipment";
            colEquipment.Name = "colEquipment";
            colEquipment.ReadOnly = true;
            colEquipment.Width = 200;
            // 
            // colDateBorrowed
            // 
            colDateBorrowed.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDateBorrowed.DataPropertyName = "DateBorrowed";
            colDateBorrowed.HeaderText = "Date Borrowed";
            colDateBorrowed.Name = "colDateBorrowed";
            colDateBorrowed.ReadOnly = true;
            colDateBorrowed.Width = 140;
            // 
            // colDueDate
            // 
            colDueDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDueDate.DataPropertyName = "DueDate";
            colDueDate.HeaderText = "Due Date";
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            colDueDate.Width = 140;
            // 
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colStatus.DataPropertyName = "Status";
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 120;
            // 
            // lblRecentRecordsTitle
            // 
            lblRecentRecordsTitle.BackColor = Color.Transparent;
            lblRecentRecordsTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentRecordsTitle.ForeColor = Color.FromArgb(30, 50, 75);
            lblRecentRecordsTitle.Location = new Point(20, 15);
            lblRecentRecordsTitle.Name = "lblRecentRecordsTitle";
            lblRecentRecordsTitle.Size = new Size(400, 35);
            lblRecentRecordsTitle.TabIndex = 0;
            lblRecentRecordsTitle.Text = "Recent Borrowing Records";
            // 
            // pnlTotalEquipment
            // 
            pnlTotalEquipment.BackColor = Color.White;
            pnlTotalEquipment.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalEquipment.Controls.Add(lblTotalEquipmentDescription);
            pnlTotalEquipment.Controls.Add(lblTotalEquipmentCount);
            pnlTotalEquipment.Controls.Add(lblTotalEquipmentTitle);
            pnlTotalEquipment.Location = new Point(25, 115);
            pnlTotalEquipment.Name = "pnlTotalEquipment";
            pnlTotalEquipment.Size = new Size(225, 135);
            pnlTotalEquipment.TabIndex = 2;
            // 
            // lblTotalEquipmentDescription
            // 
            lblTotalEquipmentDescription.BackColor = Color.Transparent;
            lblTotalEquipmentDescription.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalEquipmentDescription.ForeColor = Color.FromArgb(130, 140, 150);
            lblTotalEquipmentDescription.Location = new Point(15, 100);
            lblTotalEquipmentDescription.Name = "lblTotalEquipmentDescription";
            lblTotalEquipmentDescription.Size = new Size(195, 20);
            lblTotalEquipmentDescription.TabIndex = 2;
            lblTotalEquipmentDescription.Text = "Registered equipment items";
            // 
            // lblTotalEquipmentCount
            // 
            lblTotalEquipmentCount.BackColor = Color.Transparent;
            lblTotalEquipmentCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEquipmentCount.ForeColor = Color.FromArgb(30, 50, 75);
            lblTotalEquipmentCount.Location = new Point(15, 45);
            lblTotalEquipmentCount.Name = "lblTotalEquipmentCount";
            lblTotalEquipmentCount.Size = new Size(195, 45);
            lblTotalEquipmentCount.TabIndex = 1;
            lblTotalEquipmentCount.Text = "0";
            // 
            // lblTotalEquipmentTitle
            // 
            lblTotalEquipmentTitle.BackColor = Color.Transparent;
            lblTotalEquipmentTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEquipmentTitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblTotalEquipmentTitle.Location = new Point(15, 15);
            lblTotalEquipmentTitle.Name = "lblTotalEquipmentTitle";
            lblTotalEquipmentTitle.Size = new Size(195, 25);
            lblTotalEquipmentTitle.TabIndex = 0;
            lblTotalEquipmentTitle.Text = "TOTAL EQUIPMENT";
            // 
            // pnlAvailableEquipment
            // 
            pnlAvailableEquipment.BackColor = Color.White;
            pnlAvailableEquipment.BorderStyle = BorderStyle.FixedSingle;
            pnlAvailableEquipment.Controls.Add(lblAvailableDescription);
            pnlAvailableEquipment.Controls.Add(lblAvailableCount);
            pnlAvailableEquipment.Controls.Add(lblAvailableTitle);
            pnlAvailableEquipment.Location = new Point(265, 115);
            pnlAvailableEquipment.Name = "pnlAvailableEquipment";
            pnlAvailableEquipment.Size = new Size(225, 135);
            pnlAvailableEquipment.TabIndex = 3;
            // 
            // lblAvailableDescription
            // 
            lblAvailableDescription.BackColor = Color.Transparent;
            lblAvailableDescription.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableDescription.ForeColor = Color.FromArgb(130, 140, 150);
            lblAvailableDescription.Location = new Point(15, 100);
            lblAvailableDescription.Name = "lblAvailableDescription";
            lblAvailableDescription.Size = new Size(195, 20);
            lblAvailableDescription.TabIndex = 4;
            lblAvailableDescription.Text = "Ready for borrowing";
            // 
            // lblAvailableCount
            // 
            lblAvailableCount.BackColor = Color.Transparent;
            lblAvailableCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableCount.ForeColor = Color.FromArgb(30, 50, 75);
            lblAvailableCount.Location = new Point(15, 45);
            lblAvailableCount.Name = "lblAvailableCount";
            lblAvailableCount.Size = new Size(195, 45);
            lblAvailableCount.TabIndex = 3;
            lblAvailableCount.Text = "0";
            // 
            // lblAvailableTitle
            // 
            lblAvailableTitle.BackColor = Color.Transparent;
            lblAvailableTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableTitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblAvailableTitle.Location = new Point(15, 15);
            lblAvailableTitle.Name = "lblAvailableTitle";
            lblAvailableTitle.Size = new Size(195, 25);
            lblAvailableTitle.TabIndex = 1;
            lblAvailableTitle.Text = "AVAILABLE EQUIPMENT";
            // 
            // pnlBorrowedEquipment
            // 
            pnlBorrowedEquipment.BackColor = Color.White;
            pnlBorrowedEquipment.BorderStyle = BorderStyle.FixedSingle;
            pnlBorrowedEquipment.Controls.Add(lblBorrowedDescription);
            pnlBorrowedEquipment.Controls.Add(lblBorrowedCount);
            pnlBorrowedEquipment.Controls.Add(lblBorrowedTitle);
            pnlBorrowedEquipment.Location = new Point(505, 115);
            pnlBorrowedEquipment.Name = "pnlBorrowedEquipment";
            pnlBorrowedEquipment.Size = new Size(225, 135);
            pnlBorrowedEquipment.TabIndex = 4;
            // 
            // lblBorrowedDescription
            // 
            lblBorrowedDescription.BackColor = Color.Transparent;
            lblBorrowedDescription.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBorrowedDescription.ForeColor = Color.FromArgb(130, 140, 150);
            lblBorrowedDescription.Location = new Point(15, 100);
            lblBorrowedDescription.Name = "lblBorrowedDescription";
            lblBorrowedDescription.Size = new Size(195, 20);
            lblBorrowedDescription.TabIndex = 4;
            lblBorrowedDescription.Text = "Currently on loan";
            // 
            // lblBorrowedCount
            // 
            lblBorrowedCount.BackColor = Color.Transparent;
            lblBorrowedCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowedCount.ForeColor = Color.FromArgb(30, 50, 75);
            lblBorrowedCount.Location = new Point(15, 45);
            lblBorrowedCount.Name = "lblBorrowedCount";
            lblBorrowedCount.Size = new Size(195, 45);
            lblBorrowedCount.TabIndex = 3;
            lblBorrowedCount.Text = "0";
            // 
            // lblBorrowedTitle
            // 
            lblBorrowedTitle.BackColor = Color.Transparent;
            lblBorrowedTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowedTitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblBorrowedTitle.Location = new Point(15, 15);
            lblBorrowedTitle.Name = "lblBorrowedTitle";
            lblBorrowedTitle.Size = new Size(195, 25);
            lblBorrowedTitle.TabIndex = 1;
            lblBorrowedTitle.Text = "BORROWED EQUIPMENT";
            // 
            // pnlOverdueEquipment
            // 
            pnlOverdueEquipment.BackColor = Color.White;
            pnlOverdueEquipment.BorderStyle = BorderStyle.FixedSingle;
            pnlOverdueEquipment.Controls.Add(lblOverdueDescription);
            pnlOverdueEquipment.Controls.Add(lblOverdueCount);
            pnlOverdueEquipment.Controls.Add(lblOverdueTitle);
            pnlOverdueEquipment.Location = new Point(745, 115);
            pnlOverdueEquipment.Name = "pnlOverdueEquipment";
            pnlOverdueEquipment.Size = new Size(225, 135);
            pnlOverdueEquipment.TabIndex = 5;
            // 
            // lblOverdueDescription
            // 
            lblOverdueDescription.BackColor = Color.Transparent;
            lblOverdueDescription.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOverdueDescription.ForeColor = Color.FromArgb(130, 140, 150);
            lblOverdueDescription.Location = new Point(15, 100);
            lblOverdueDescription.Name = "lblOverdueDescription";
            lblOverdueDescription.Size = new Size(195, 20);
            lblOverdueDescription.TabIndex = 4;
            lblOverdueDescription.Text = "Past return date";
            // 
            // lblOverdueCount
            // 
            lblOverdueCount.BackColor = Color.Transparent;
            lblOverdueCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueCount.ForeColor = Color.FromArgb(30, 50, 75);
            lblOverdueCount.Location = new Point(15, 45);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Size = new Size(195, 45);
            lblOverdueCount.TabIndex = 3;
            lblOverdueCount.Text = "0";
            // 
            // lblOverdueTitle
            // 
            lblOverdueTitle.BackColor = Color.Transparent;
            lblOverdueTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueTitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblOverdueTitle.Location = new Point(15, 15);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Size = new Size(195, 25);
            lblOverdueTitle.TabIndex = 1;
            lblOverdueTitle.Text = "OVERDUE EQUIPMENT";
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.BackColor = Color.Transparent;
            lblDashboardTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.ForeColor = Color.FromArgb(30, 50, 75);
            lblDashboardTitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblDashboardTitle.Location = new Point(25, 25);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(400, 40);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Dashboard Overview";
            // 
            // lblDashboardSubtitle
            // 
            lblDashboardSubtitle.BackColor = Color.Transparent;
            lblDashboardSubtitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblDashboardSubtitle.Location = new Point(25, 68);
            lblDashboardSubtitle.Name = "lblDashboardSubtitle";
            lblDashboardSubtitle.Size = new Size(600, 25);
            lblDashboardSubtitle.TabIndex = 1;
            lblDashboardSubtitle.Text = "Welcome to BorrowEase Equipment Management System";
            lblDashboardSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlEquipmentPage
            // 
            pnlEquipmentPage.AutoScroll = true;
            pnlEquipmentPage.Controls.Add(pnlEquipmentTable);
            pnlEquipmentPage.Controls.Add(lblEquipmentSubtitle);
            pnlEquipmentPage.Controls.Add(lblEquipmentTitle);
            pnlEquipmentPage.Controls.Add(btnDeleteEquipment);
            pnlEquipmentPage.Controls.Add(btnEditEquipment);
            pnlEquipmentPage.Controls.Add(btnAddEquipment);
            pnlEquipmentPage.Controls.Add(btnSearchEquipment);
            pnlEquipmentPage.Controls.Add(txtSearchEquipment);
            pnlEquipmentPage.Dock = DockStyle.Fill;
            pnlEquipmentPage.Location = new Point(0, 0);
            pnlEquipmentPage.Name = "pnlEquipmentPage";
            pnlEquipmentPage.Size = new Size(1034, 787);
            pnlEquipmentPage.TabIndex = 7;
            pnlEquipmentPage.Visible = false;
            // 
            // pnlEquipmentTable
            // 
            pnlEquipmentTable.BackColor = Color.White;
            pnlEquipmentTable.BorderStyle = BorderStyle.FixedSingle;
            pnlEquipmentTable.Controls.Add(dgvEquipment);
            pnlEquipmentTable.Controls.Add(lblInventoryTitle);
            pnlEquipmentTable.Location = new Point(25, 175);
            pnlEquipmentTable.Name = "pnlEquipmentTable";
            pnlEquipmentTable.Size = new Size(1000, 515);
            pnlEquipmentTable.TabIndex = 7;
            // 
            // dgvEquipment
            // 
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.AllowUserToDeleteRows = false;
            dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipment.BackgroundColor = Color.White;
            dgvEquipment.BorderStyle = BorderStyle.None;
            dgvEquipment.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 241, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(35, 55, 80);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEquipment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipment.Columns.AddRange(new DataGridViewColumn[] { colEquipmentID, colEquipmentName, colCategory, colQuantity, colAvailable, colCondition, colEquipmentStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 55, 70);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(225, 238, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 50, 75);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvEquipment.DefaultCellStyle = dataGridViewCellStyle2;
            dgvEquipment.EnableHeadersVisualStyles = false;
            dgvEquipment.GridColor = Color.FromArgb(230, 235, 240);
            dgvEquipment.Location = new Point(20, 60);
            dgvEquipment.MultiSelect = false;
            dgvEquipment.Name = "dgvEquipment";
            dgvEquipment.ReadOnly = true;
            dgvEquipment.RowHeadersVisible = false;
            dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipment.Size = new Size(960, 435);
            dgvEquipment.TabIndex = 1;
            // 
            // colEquipmentID
            // 
            colEquipmentID.DataPropertyName = "EquipmentID";
            colEquipmentID.HeaderText = "Equipment ID";
            colEquipmentID.Name = "colEquipmentID";
            colEquipmentID.ReadOnly = true;
            // 
            // colEquipmentName
            // 
            colEquipmentName.DataPropertyName = "EquipmentName";
            colEquipmentName.HeaderText = "Equipment Name";
            colEquipmentName.Name = "colEquipmentName";
            colEquipmentName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.DataPropertyName = "Category";
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colAvailable
            // 
            colAvailable.DataPropertyName = "Available";
            colAvailable.HeaderText = "Available";
            colAvailable.Name = "colAvailable";
            colAvailable.ReadOnly = true;
            // 
            // colCondition
            // 
            colCondition.DataPropertyName = "Condition";
            colCondition.HeaderText = "Condition";
            colCondition.Name = "colCondition";
            colCondition.ReadOnly = true;
            // 
            // colEquipmentStatus
            // 
            colEquipmentStatus.DataPropertyName = "Status";
            colEquipmentStatus.HeaderText = "Status";
            colEquipmentStatus.Name = "colEquipmentStatus";
            colEquipmentStatus.ReadOnly = true;
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.BackColor = Color.Transparent;
            lblInventoryTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventoryTitle.ForeColor = Color.FromArgb(30, 50, 75);
            lblInventoryTitle.Location = new Point(20, 15);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(400, 35);
            lblInventoryTitle.TabIndex = 0;
            lblInventoryTitle.Text = "Equipment Inventory";
            // 
            // lblEquipmentSubtitle
            // 
            lblEquipmentSubtitle.BackColor = Color.Transparent;
            lblEquipmentSubtitle.ForeColor = Color.FromArgb(110, 120, 130);
            lblEquipmentSubtitle.Location = new Point(25, 68);
            lblEquipmentSubtitle.Name = "lblEquipmentSubtitle";
            lblEquipmentSubtitle.Size = new Size(650, 25);
            lblEquipmentSubtitle.TabIndex = 1;
            lblEquipmentSubtitle.Text = "Manage, monitor, and organize your equipment inventory.";
            // 
            // lblEquipmentTitle
            // 
            lblEquipmentTitle.BackColor = Color.Transparent;
            lblEquipmentTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipmentTitle.ForeColor = Color.FromArgb(30, 50, 75);
            lblEquipmentTitle.Location = new Point(25, 25);
            lblEquipmentTitle.Name = "lblEquipmentTitle";
            lblEquipmentTitle.Size = new Size(500, 40);
            lblEquipmentTitle.TabIndex = 0;
            lblEquipmentTitle.Text = "Equipment Management";
            lblEquipmentTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDeleteEquipment
            // 
            btnDeleteEquipment.BackColor = Color.FromArgb(190, 65, 65);
            btnDeleteEquipment.FlatAppearance.BorderSize = 0;
            btnDeleteEquipment.FlatStyle = FlatStyle.Flat;
            btnDeleteEquipment.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteEquipment.ForeColor = Color.White;
            btnDeleteEquipment.Location = new Point(860, 113);
            btnDeleteEquipment.Name = "btnDeleteEquipment";
            btnDeleteEquipment.Size = new Size(105, 38);
            btnDeleteEquipment.TabIndex = 6;
            btnDeleteEquipment.Text = "Delete";
            btnDeleteEquipment.UseVisualStyleBackColor = false;
            // 
            // btnEditEquipment
            // 
            btnEditEquipment.BackColor = Color.FromArgb(38, 105, 170);
            btnEditEquipment.FlatAppearance.BorderSize = 0;
            btnEditEquipment.FlatStyle = FlatStyle.Flat;
            btnEditEquipment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditEquipment.ForeColor = Color.White;
            btnEditEquipment.Location = new Point(740, 113);
            btnEditEquipment.Name = "btnEditEquipment";
            btnEditEquipment.Size = new Size(105, 38);
            btnEditEquipment.TabIndex = 5;
            btnEditEquipment.Text = "Edit";
            btnEditEquipment.UseVisualStyleBackColor = false;
            // 
            // btnAddEquipment
            // 
            btnAddEquipment.BackColor = Color.FromArgb(34, 139, 94);
            btnAddEquipment.FlatStyle = FlatStyle.Flat;
            btnAddEquipment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddEquipment.ForeColor = Color.White;
            btnAddEquipment.Location = new Point(590, 113);
            btnAddEquipment.Name = "btnAddEquipment";
            btnAddEquipment.Size = new Size(135, 38);
            btnAddEquipment.TabIndex = 4;
            btnAddEquipment.Text = "+ Add Equipment";
            btnAddEquipment.UseVisualStyleBackColor = false;
            // 
            // btnSearchEquipment
            // 
            btnSearchEquipment.BackColor = Color.FromArgb(38, 105, 170);
            btnSearchEquipment.FlatStyle = FlatStyle.Flat;
            btnSearchEquipment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchEquipment.ForeColor = Color.White;
            btnSearchEquipment.Location = new Point(390, 113);
            btnSearchEquipment.Name = "btnSearchEquipment";
            btnSearchEquipment.Size = new Size(105, 38);
            btnSearchEquipment.TabIndex = 3;
            btnSearchEquipment.Text = "Search";
            btnSearchEquipment.UseVisualStyleBackColor = false;
            // 
            // txtSearchEquipment
            // 
            txtSearchEquipment.BackColor = Color.White;
            txtSearchEquipment.BorderStyle = BorderStyle.FixedSingle;
            txtSearchEquipment.ForeColor = Color.FromArgb(55, 65, 80);
            txtSearchEquipment.Location = new Point(25, 115);
            txtSearchEquipment.Name = "txtSearchEquipment";
            txtSearchEquipment.Size = new Size(350, 25);
            txtSearchEquipment.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1264, 862);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(45, 55, 70);
            MinimumSize = new Size(1100, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BorrowEase - Equipment Management";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlDashboardPage.ResumeLayout(false);
            pnlRecentRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentRecords).EndInit();
            pnlTotalEquipment.ResumeLayout(false);
            pnlAvailableEquipment.ResumeLayout(false);
            pnlBorrowedEquipment.ResumeLayout(false);
            pnlOverdueEquipment.ResumeLayout(false);
            pnlEquipmentPage.ResumeLayout(false);
            pnlEquipmentPage.PerformLayout();
            pnlEquipmentTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblLogo;
        private Label lblHeaderSubtitle;
        private Label lblUserName;
        private Label lblMenuTitle;
        private Button btnDashboard;
        private Button btnEquipment;
        private Button btnBorrowers;
        private Button btnReturns;
        private Button btnHistory;
        private Label lblDashboardTitle;
        private Label lblDashboardSubtitle;
        private Panel pnlTotalEquipment;
        private Label lblTotalEquipmentCount;
        private Label lblTotalEquipmentTitle;
        private Label lblTotalEquipmentDescription;
        private Panel pnlAvailableEquipment;
        private Label lblAvailableDescription;
        private Label lblAvailableCount;
        private Label lblAvailableTitle;
        private Panel pnlBorrowedEquipment;
        private Label lblBorrowedDescription;
        private Label lblBorrowedCount;
        private Label lblBorrowedTitle;
        private Panel pnlOverdueEquipment;
        private Label lblOverdueDescription;
        private Label lblOverdueCount;
        private Label lblOverdueTitle;
        private Panel pnlRecentRecords;
        private DataGridView dgvRecentRecords;
        private Label lblRecentRecordsTitle;
        private DataGridViewTextBoxColumn colBorrowID;
        private DataGridViewTextBoxColumn colBorrower;
        private DataGridViewTextBoxColumn colEquipment;
        private DataGridViewTextBoxColumn colDateBorrowed;
        private DataGridViewTextBoxColumn colDueDate;
        private DataGridViewTextBoxColumn colStatus;
        private Panel pnlEquipmentPage;
        private Label lblEquipmentTitle;
        private TextBox txtSearchEquipment;
        private Label lblEquipmentSubtitle;
        private Button btnSearchEquipment;
        private Button btnAddEquipment;
        private Button btnEditEquipment;
        private Button btnDeleteEquipment;
        private Panel pnlEquipmentTable;
        private DataGridView dgvEquipment;
        private Label lblInventoryTitle;
        private DataGridViewTextBoxColumn colEquipmentID;
        private DataGridViewTextBoxColumn colEquipmentName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colAvailable;
        private DataGridViewTextBoxColumn colCondition;
        private DataGridViewTextBoxColumn colEquipmentStatus;
        private Panel pnlDashboardPage;
    }
}
