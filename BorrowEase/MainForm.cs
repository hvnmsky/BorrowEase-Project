using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BorrowEase
{
    public partial class MainForm : Form
    {
        public static BindingList<Equipment> SharedEquipments { get; } = new BindingList<Equipment>();
        public static List<BorrowerRecord> SharedBorrowers { get; } = new List<BorrowerRecord>();
        public static List<BorrowTransactionRecord> SharedTransactions { get; } = new List<BorrowTransactionRecord>();

        private BindingSource equipmentBindingSource = new BindingSource();

        private int editingEquipmentId = -1;
        private const decimal DailyPenaltyRate = 100m;

        private readonly Color NavyPrimary = Color.FromArgb(21, 43, 68);
        private readonly Color BlueAccent = Color.FromArgb(40, 107, 170);
        private readonly Color GreenAction = Color.FromArgb(40, 145, 100);
        private readonly Color RedDanger = Color.FromArgb(190, 65, 65);
        private readonly Color BgLight = Color.FromArgb(245, 247, 250);
        private readonly Color TextDark = Color.FromArgb(45, 55, 70);

        public MainForm()
        {
            InitializeComponent();

            SetupEquipmentTable();
            InitializeModuleControls();
            WireAllEvents();

            ShowPage(pnlDashboardPage, btnDashboard);
            RefreshDashboard();
        }

        public class Equipment
        {
            public int EquipmentID { get; set; }
            public string EquipmentName { get; set; } = "";
            public string Category { get; set; } = "";
            public int Quantity { get; set; }
            public int Available { get; set; }
            public string Condition { get; set; } = "Good";
            public string Status { get; set; } = "Available";
        }

        public class BorrowerRecord
        {
            public int BorrowerID { get; set; }
            public string BorrowerNumber { get; set; } = "";
            public string FullName { get; set; } = "";
            public string BorrowerType { get; set; } = "Student";
            public string DepartmentCourse { get; set; } = "";
            public string ContactNumber { get; set; } = "";
            public string AccountStatus { get; set; } = "Active";

            public override string ToString() => $"{BorrowerNumber} - {FullName} ({BorrowerType})";
        }

        public class BorrowTransactionRecord
        {
            public int TransactionID { get; set; }
            public int BorrowerID { get; set; }
            public string BorrowerNumber { get; set; } = "";
            public string BorrowerName { get; set; } = "";
            public int EquipmentID { get; set; }
            public string EquipmentName { get; set; } = "";
            public int Qty { get; set; } = 1;
            public string TransactionType { get; set; } = "Borrow";
            public DateTime DateBorrowed { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? DateReturned { get; set; }
            public string Status { get; set; } = "Borrowed";
            public string EquipmentCondition { get; set; } = "Good";
            public decimal PenaltyFee { get; set; } = 0m;

            public bool IsOverdue(DateTime? refDate = null)
            {
                DateTime check = (refDate ?? DateReturned ?? DateTime.Today).Date;
                return check > DueDate.Date;
            }

            public int GetDaysOverdue(DateTime? refDate = null)
            {
                DateTime check = (refDate ?? DateReturned ?? DateTime.Today).Date;
                return check > DueDate.Date ? (check - DueDate.Date).Days : 0;
            }

            public decimal ComputePenalty(DateTime? refDate = null)
            {
                int days = GetDaysOverdue(refDate);
                return days > 0 ? days * DailyPenaltyRate : 0m;
            }
        }

        private void InitializeModuleControls()
        {
            cmbBorrowerType.Items.Clear();
            cmbBorrowerType.Items.AddRange(new object[] { "All Types", "Student", "Faculty", "Staff" });
            cmbBorrowerType.SelectedIndex = 0;

            cmbBorrowerStatus.Items.Clear();
            cmbBorrowerStatus.Items.AddRange(new object[] { "All Statuses", "Active", "Inactive" });
            cmbBorrowerStatus.SelectedIndex = 0;

            cmbReturnStatus.Items.Clear();
            cmbReturnStatus.Items.AddRange(new object[] { "All Statuses", "Borrowed", "Overdue", "Returned", "Returned with Damage", "Incomplete Return" });
            cmbReturnStatus.SelectedIndex = 0;

            cmbHistoryType.Items.Clear();
            cmbHistoryType.Items.AddRange(new object[] { "All Transactions", "Borrow", "Return" });
            cmbHistoryType.SelectedIndex = 0;

            dtpHistoryDate.ShowCheckBox = true;
            dtpHistoryDate.Checked = false;

            cmbAddEquipmentCategory.Items.Clear();
            cmbAddEquipmentCategory.Items.AddRange(new object[] { "Electronics", "Accessories", "Audio/Visual", "Furniture", "Tools", "Other" });
            cmbAddEquipmentStatus.Items.Clear();
            cmbAddEquipmentStatus.Items.AddRange(new object[] { "Available", "Maintenance", "Unavailable" });

            cmbEditEquipmentCategory.Items.Clear();
            cmbEditEquipmentCategory.Items.AddRange(new object[] { "Electronics", "Accessories", "Audio/Visual", "Furniture", "Tools", "Other" });
            cmbEditEquipmentStatus.Items.Clear();
            cmbEditEquipmentStatus.Items.AddRange(new object[] { "Available", "Maintenance", "Unavailable" });

            SetupPlaceholder(txtSearchBorrowers, "Search ID, Name, or Course...");
            SetupPlaceholder(txtSearchReturns, "Search Borrowing ID, Borrower, or Equipment...");
            SetupPlaceholder(txtSearchHistory, "Search Transaction ID, Borrower, or Equipment...");

            StyleDataGridView(dgvBorrowers);
            StyleDataGridView(dgvReturns);
            StyleDataGridView(dgvHistory);
            StyleDataGridView(dgvRecentRecords);
        }

        private void WireAllEvents()
        {
            btnSaveNewEquipment.Click -= btnSaveNewEquipment_Click;
            btnSaveNewEquipment.Click += btnSaveNewEquipment_Click;
            btnCancelAddEquipment.Click -= btnCancelAddEquipment_Click;
            btnCancelAddEquipment.Click += btnCancelAddEquipment_Click;
            btnSaveEditedEquipment.Click -= btnSaveEditedEquipment_Click;
            btnSaveEditedEquipment.Click += btnSaveEditedEquipment_Click;
            btnCancelEditEquipment.Click -= btnCancelEditEquipment_Click;
            btnCancelEditEquipment.Click += btnCancelEditEquipment_Click;

            btnAddBorrower.Click -= btnBorrowers_Click;
            btnAddBorrower.Click -= btnAddBorrower_Click;
            btnAddBorrower.Click += btnAddBorrower_Click;

            btnEditBorrower.Click -= btnEditBorrower_Click;
            btnEditBorrower.Click += btnEditBorrower_Click;

            btnDeleteBorrower.Click -= btnDeleteBorrower_Click;
            btnDeleteBorrower.Click += btnDeleteBorrower_Click;

            btnSearchBorrowers.Click -= btnSearchBorrowers_Click;
            btnSearchBorrowers.Click += btnSearchBorrowers_Click;
            cmbBorrowerType.SelectedIndexChanged += (s, e) => RefreshBorrowersGrid();
            cmbBorrowerStatus.SelectedIndexChanged += (s, e) => RefreshBorrowersGrid();

            if (pnlBorrowersPage.Controls["btnQuickBorrow"] == null)
            {
                Button btnQuickBorrow = new Button
                {
                    Name = "btnQuickBorrow",
                    Text = "+ Borrow Equipment",
                    BackColor = NavyPrimary,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = btnDeleteBorrower.Font,
                    Cursor = Cursors.Hand,
                    Location = new Point(btnDeleteBorrower.Right + 15, btnDeleteBorrower.Top),
                    Size = new Size(225, btnDeleteBorrower.Height)
                };
                btnQuickBorrow.FlatAppearance.BorderSize = 0;
                btnQuickBorrow.Click += (s, e) => OpenBorrowEquipmentModal();
                pnlBorrowersPage.Controls.Add(btnQuickBorrow);
            }

            btnProcessReturn.Click -= btnProcessReturn_Click;
            btnProcessReturn.Click += btnProcessReturn_Click;

            btnViewReturnDetails.Click -= btnViewReturnDetails_Click;
            btnViewReturnDetails.Click += btnViewReturnDetails_Click;

            btnSearchReturns.Click -= btnSearchReturns_Click;
            btnSearchReturns.Click += btnSearchReturns_Click;
            cmbReturnStatus.SelectedIndexChanged += (s, e) => RefreshReturnsGrid();

            btnSearchHistory.Click -= btnSearchHistory_Click;
            btnSearchHistory.Click += btnSearchHistory_Click;

            btnClearHistory.Click -= btnClearHistory_Click;
            btnClearHistory.Click += btnClearHistory_Click;

            btnViewHistoryDetails.Click -= btnViewHistoryDetails_Click;
            btnViewHistoryDetails.Click += btnViewHistoryDetails_Click;
            cmbHistoryType.SelectedIndexChanged += (s, e) => RefreshHistoryGrid();
            dtpHistoryDate.ValueChanged += (s, e) => RefreshHistoryGrid();
        }

        private void SetupPlaceholder(TextBox tb, string placeholder)
        {
            tb.Tag = placeholder;
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;

            tb.Enter += (s, e) =>
            {
                if (tb.Text == placeholder)
                {
                    tb.Text = "";
                    tb.ForeColor = TextDark;
                }
            };

            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = placeholder;
                    tb.ForeColor = Color.Gray;
                }
            };
        }

        private string GetSearchText(TextBox tb)
        {
            string placeholder = tb.Tag as string ?? "";
            return tb.Text == placeholder ? "" : tb.Text.Trim();
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(230, 233, 237);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = NavyPrimary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 42;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 250);
            dgv.DefaultCellStyle.SelectionForeColor = NavyPrimary;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = BgLight;
            dgv.RowTemplate.Height = 38;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
        }

        private void SetupEquipmentTable()
        {
            equipmentBindingSource.DataSource = SharedEquipments;
            dgvEquipment.AutoGenerateColumns = false;
            dgvEquipment.DataSource = equipmentBindingSource;
        }

        private void ShowPage(Panel targetPage, Button? activeBtn)
        {
            pnlDashboardPage.Visible = false;
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            targetPage.Visible = true;
            targetPage.BringToFront();

            if (activeBtn != null)
                SetActiveNavigation(activeBtn);
        }

        private void SetActiveNavigation(Button activeButton)
        {
            Button[] navigationButtons = { btnDashboard, btnEquipment, btnBorrowers, btnReturns, btnHistory };

            foreach (Button button in navigationButtons)
            {
                button.BackColor = NavyPrimary;
                button.ForeColor = Color.White;
                button.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }

            activeButton.BackColor = BlueAccent;
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        }

        private void RefreshDashboard()
        {
            foreach (var tx in SharedTransactions.Where(t => t.DateReturned == null))
            {
                tx.Status = tx.IsOverdue() ? "Overdue" : "Borrowed";
            }

            int totalItems = SharedEquipments.Sum(e => e.Quantity);
            int availableItems = SharedEquipments.Sum(e => e.Available);
            int borrowedItems = SharedTransactions.Where(t => t.DateReturned == null).Sum(t => t.Qty);
            int overdueItems = SharedTransactions.Where(t => t.DateReturned == null && t.IsOverdue()).Sum(t => t.Qty);

            lblTotalEquipmentCount.Text = totalItems.ToString();
            lblAvailableCount.Text = availableItems.ToString();
            lblBorrowedCount.Text = borrowedItems.ToString();
            lblOverdueCount.Text = overdueItems.ToString();

            dgvRecentRecords.Rows.Clear();
            foreach (var tx in SharedTransactions.OrderByDescending(t => t.TransactionID).Take(10))
            {
                dgvRecentRecords.Rows.Add(
                    $"TX-{tx.TransactionID}",
                    tx.BorrowerName,
                    $"{tx.EquipmentName} (x{tx.Qty})",
                    tx.DateBorrowed.ToString("yyyy-MM-dd"),
                    tx.DueDate.ToString("yyyy-MM-dd"),
                    tx.Status
                );
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowPage(pnlDashboardPage, btnDashboard);
            RefreshDashboard();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(pnlDashboardPage, btnDashboard);
            RefreshDashboard();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            ShowPage(pnlEquipmentPage, btnEquipment);
            ShowEquipmentList();
        }

        private void SearchEquipment()
        {
            string keyword = txtSearchEquipment.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadAllEquipment();
                return;
            }

            var filtered = SharedEquipments
                .Where(item =>
                    item.EquipmentName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    item.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    item.Status.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    item.EquipmentID.ToString().Contains(keyword))
                .ToList();

            equipmentBindingSource.DataSource = filtered;
            equipmentBindingSource.ResetBindings(false);
        }

        private void LoadAllEquipment()
        {
            equipmentBindingSource.DataSource = SharedEquipments;
            equipmentBindingSource.ResetBindings(false);
        }

        private void ShowEquipmentList()
        {
            pnlAddEquipmentForm.Visible = false;
            pnlEquipmentForm.Visible = false;

            txtSearchEquipment.Visible = true;
            btnSearchEquipment.Visible = true;
            btnAddEquipment.Visible = true;
            btnEditEquipment.Visible = true;
            btnDeleteEquipment.Visible = true;
            dgvEquipment.Visible = true;

            LoadAllEquipment();
        }

        private void btnSearchEquipment_Click(object sender, EventArgs e) => SearchEquipment();
        private void btnSearchEquipment_Click_1(object sender, EventArgs e) => SearchEquipment();

        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            txtSearchEquipment.Visible = false;
            btnSearchEquipment.Visible = false;
            btnAddEquipment.Visible = false;
            btnEditEquipment.Visible = false;
            btnDeleteEquipment.Visible = false;
            dgvEquipment.Visible = false;
            pnlEquipmentForm.Visible = false;

            txtAddEquipmentName.Clear();
            cmbAddEquipmentCategory.SelectedIndex = 0;
            numAddEquipmentQuantity.Value = 1;
            cmbAddEquipmentStatus.SelectedIndex = 0;

            pnlAddEquipmentForm.Visible = true;
            pnlAddEquipmentForm.BringToFront();
        }

        private void btnSaveNewEquipment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddEquipmentName.Text) ||
                cmbAddEquipmentCategory.SelectedIndex == -1 ||
                cmbAddEquipmentStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all equipment fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newId = SharedEquipments.Count == 0 ? 1 : SharedEquipments.Max(item => item.EquipmentID) + 1;
            int qty = (int)numAddEquipmentQuantity.Value;

            SharedEquipments.Add(new Equipment
            {
                EquipmentID = newId,
                EquipmentName = txtAddEquipmentName.Text.Trim(),
                Category = cmbAddEquipmentCategory.Text,
                Quantity = qty,
                Available = qty,
                Condition = "Good",
                Status = cmbAddEquipmentStatus.Text
            });

            ShowEquipmentList();
            RefreshDashboard();
            MessageBox.Show("Equipment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelAddEquipment_Click(object sender, EventArgs e) => ShowEquipmentList();

        private void btnEditEquipment_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment record to edit.", "No Equipment Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvEquipment.SelectedRows[0].DataBoundItem is not Equipment selectedEquipment) return;

            editingEquipmentId = selectedEquipment.EquipmentID;
            txtEditEquipmentName.Text = selectedEquipment.EquipmentName;
            cmbEditEquipmentCategory.Text = selectedEquipment.Category;
            numEditEquipmentQuantity.Value = selectedEquipment.Quantity;
            cmbEditEquipmentStatus.Text = selectedEquipment.Status;

            txtSearchEquipment.Visible = false;
            btnSearchEquipment.Visible = false;
            btnAddEquipment.Visible = false;
            btnEditEquipment.Visible = false;
            btnDeleteEquipment.Visible = false;
            dgvEquipment.Visible = false;
            pnlAddEquipmentForm.Visible = false;

            pnlEquipmentForm.Visible = true;
            pnlEquipmentForm.BringToFront();
        }

        private void btnSaveEditedEquipment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditEquipmentName.Text))
            {
                MessageBox.Show("Please complete all equipment fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Equipment? selectedEquipment = SharedEquipments.FirstOrDefault(item => item.EquipmentID == editingEquipmentId);
            if (selectedEquipment == null) return;

            int borrowedCount = selectedEquipment.Quantity - selectedEquipment.Available;
            int newTotal = (int)numEditEquipmentQuantity.Value;

            if (newTotal < borrowedCount)
            {
                MessageBox.Show($"Cannot set total quantity below currently borrowed units ({borrowedCount}).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedEquipment.EquipmentName = txtEditEquipmentName.Text.Trim();
            selectedEquipment.Category = cmbEditEquipmentCategory.Text;
            selectedEquipment.Quantity = newTotal;
            selectedEquipment.Available = newTotal - borrowedCount;
            selectedEquipment.Status = selectedEquipment.Available > 0 ? cmbEditEquipmentStatus.Text : "Unavailable";

            editingEquipmentId = -1;
            ShowEquipmentList();
            RefreshDashboard();
            MessageBox.Show("Equipment updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelEditEquipment_Click(object sender, EventArgs e)
        {
            editingEquipmentId = -1;
            ShowEquipmentList();
        }

        private void btnDeleteEquipment_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment record to delete.", "No Equipment Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvEquipment.SelectedRows[0].DataBoundItem is not Equipment selectedEquipment) return;

            if (selectedEquipment.Available < selectedEquipment.Quantity)
            {
                MessageBox.Show("Cannot delete equipment that currently has active borrowed units.", "Active Borrow Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to delete {selectedEquipment.EquipmentName}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SharedEquipments.Remove(selectedEquipment);
                LoadAllEquipment();
                RefreshDashboard();
                MessageBox.Show("Equipment deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBorrowers_Click(object sender, EventArgs e)
        {
            ShowPage(pnlBorrowersPage, btnBorrowers);
            RefreshBorrowersGrid();
        }

        private void RefreshBorrowersGrid()
        {
            string keyword = GetSearchText(txtSearchBorrowers);
            string typeFilter = cmbBorrowerType.SelectedItem?.ToString() ?? "All Types";
            string statusFilter = cmbBorrowerStatus.SelectedItem?.ToString() ?? "All Statuses";

            var filtered = SharedBorrowers.Where(b =>
            {
                bool matchesKeyword = string.IsNullOrEmpty(keyword) ||
                    b.BorrowerID.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.BorrowerNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.DepartmentCourse.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                bool matchesType = typeFilter == "All Types" || b.BorrowerType.Equals(typeFilter, StringComparison.OrdinalIgnoreCase);
                bool matchesStatus = statusFilter == "All Statuses" || b.AccountStatus.Equals(statusFilter, StringComparison.OrdinalIgnoreCase);

                return matchesKeyword && matchesType && matchesStatus;
            }).ToList();

            dgvBorrowers.Rows.Clear();
            foreach (var b in filtered)
            {
                dgvBorrowers.Rows.Add(
                    b.BorrowerID,
                    b.DepartmentCourse,
                    b.ContactNumber,
                    b.AccountStatus,
                    b.BorrowerType,
                    b.BorrowerNumber,
                    b.FullName
                );
            }
        }

        private void btnSearchBorrowers_Click(object sender, EventArgs e) => RefreshBorrowersGrid();

        private void btnAddBorrower_Click(object sender, EventArgs e) => OpenBorrowerEditorModal(null);

        private void btnEditBorrower_Click(object sender, EventArgs e)
        {
            if (dgvBorrowers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrower from the table to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvBorrowers.SelectedRows[0].Cells["colBorrowerID"].Value);
            var borrower = SharedBorrowers.FirstOrDefault(b => b.BorrowerID == id);
            if (borrower != null)
                OpenBorrowerEditorModal(borrower);
        }

        private void btnDeleteBorrower_Click(object sender, EventArgs e)
        {
            if (dgvBorrowers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrower to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvBorrowers.SelectedRows[0].Cells["colBorrowerID"].Value);
            var borrower = SharedBorrowers.FirstOrDefault(b => b.BorrowerID == id);
            if (borrower == null) return;

            bool hasActiveLoans = SharedTransactions.Any(t => t.BorrowerID == id && t.DateReturned == null);
            if (hasActiveLoans)
            {
                MessageBox.Show("Cannot delete this borrower because they still have unreturned equipment.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Delete borrower {borrower.FullName}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SharedBorrowers.Remove(borrower);
                RefreshBorrowersGrid();
                MessageBox.Show("Borrower removed successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenBorrowerEditorModal(BorrowerRecord? existing)
        {
            bool isEdit = existing != null;
            using Form modal = CreateStyledModal(isEdit ? "Edit Borrower Information" : "Register New Borrower", 480, 505);

            int nextNum = SharedBorrowers.Count == 0 ? 1 : SharedBorrowers.Max(b => b.BorrowerID) + 1;
            TextBox txtNum = AddModalTextBox(modal, "Borrower / ID Number:", 25, existing?.BorrowerNumber ?? $"BRW-{202600 + nextNum}");
            TextBox txtName = AddModalTextBox(modal, "Full Name:", 92, existing?.FullName ?? "");
            ComboBox cmbType = AddModalComboBox(modal, "Borrower Type:", 159, new[] { "Student", "Faculty", "Staff" }, existing?.BorrowerType ?? "Student");
            TextBox txtDept = AddModalTextBox(modal, "Department / Course:", 226, existing?.DepartmentCourse ?? "");
            TextBox txtContact = AddModalTextBox(modal, "Contact Number:", 293, existing?.ContactNumber ?? "");
            ComboBox cmbStatus = AddModalComboBox(modal, "Account Status:", 360, new[] { "Active", "Inactive" }, existing?.AccountStatus ?? "Active");

            Button btnCancel = new Button
            {
                Text = "Cancel",
                BackColor = Color.FromArgb(230, 233, 237),
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(140, 435),
                Size = new Size(125, 42),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => modal.Close();

            Button btnSave = new Button
            {
                Text = isEdit ? "Save Changes" : "Register Borrower",
                BackColor = GreenAction,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(280, 435),
                Size = new Size(175, 42),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNum.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtContact.Text))
                {
                    MessageBox.Show("Please fill in Borrower Number, Full Name, and Contact Number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (isEdit && existing != null)
                {
                    existing.BorrowerNumber = txtNum.Text.Trim();
                    existing.FullName = txtName.Text.Trim();
                    existing.BorrowerType = cmbType.Text;
                    existing.DepartmentCourse = txtDept.Text.Trim();
                    existing.ContactNumber = txtContact.Text.Trim();
                    existing.AccountStatus = cmbStatus.Text;
                }
                else
                {
                    int newId = SharedBorrowers.Count == 0 ? 1 : SharedBorrowers.Max(b => b.BorrowerID) + 1;
                    SharedBorrowers.Add(new BorrowerRecord
                    {
                        BorrowerID = newId,
                        BorrowerNumber = txtNum.Text.Trim(),
                        FullName = txtName.Text.Trim(),
                        BorrowerType = cmbType.Text,
                        DepartmentCourse = string.IsNullOrWhiteSpace(txtDept.Text) ? "General" : txtDept.Text.Trim(),
                        ContactNumber = txtContact.Text.Trim(),
                        AccountStatus = cmbStatus.Text
                    });
                }

                RefreshBorrowersGrid();
                modal.DialogResult = DialogResult.OK;
                modal.Close();
            };

            modal.Controls.Add(btnCancel);
            modal.Controls.Add(btnSave);
            modal.ShowDialog(this);
        }

        private void OpenBorrowEquipmentModal()
        {
            var activeBorrowers = SharedBorrowers.Where(b => b.AccountStatus == "Active").ToList();
            var availableEquipments = SharedEquipments.Where(eq => eq.Available > 0 && eq.Status == "Available").ToList();

            if (!activeBorrowers.Any())
            {
                MessageBox.Show("No active borrowers registered yet. Click '+ Add Borrower' or sign up a Borrower account first.", "No Borrowers Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!availableEquipments.Any())
            {
                MessageBox.Show("No available equipment in inventory yet. Please add equipment under the Equipment tab first.", "No Available Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using Form modal = CreateStyledModal("Borrow Equipment Transaction", 500, 415);

            Label lblB = new Label { Text = "Select Active Borrower:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(25, 22), AutoSize = true };
            ComboBox cboB = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(25, 48), Width = 445 };
            cboB.Items.AddRange(activeBorrowers.ToArray());
            cboB.SelectedIndex = 0;

            if (dgvBorrowers.SelectedRows.Count > 0)
            {
                int selId = Convert.ToInt32(dgvBorrowers.SelectedRows[0].Cells["colBorrowerID"].Value);
                int idx = activeBorrowers.FindIndex(b => b.BorrowerID == selId);
                if (idx >= 0) cboB.SelectedIndex = idx;
            }

            Label lblE = new Label { Text = "Select Available Equipment:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(25, 90), AutoSize = true };
            ComboBox cboE = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(25, 116), Width = 445, DisplayMember = "EquipmentName" };
            cboE.Items.AddRange(availableEquipments.ToArray());
            cboE.SelectedIndex = 0;

            Label lblStock = new Label { Text = "", ForeColor = BlueAccent, Font = new Font("Segoe UI", 9F, FontStyle.Italic), Location = new Point(25, 150), AutoSize = true };

            Label lblQ = new Label { Text = "Quantity to Borrow:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(25, 182), AutoSize = true };
            NumericUpDown numQty = new NumericUpDown { Minimum = 1, Maximum = 1, Value = 1, Location = new Point(25, 208), Width = 190 };

            Label lblDue = new Label { Text = "Due Date (Late Penalty: ₱100.00/day):", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(25, 252), AutoSize = true };
            DateTimePicker dtpDue = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(3), Location = new Point(25, 278), Width = 220 };

            void UpdateStockDisplay()
            {
                if (cboE.SelectedItem is Equipment eq)
                {
                    lblStock.Text = $"Available Stock: {eq.Available} of {eq.Quantity} ({eq.Category})";
                    numQty.Maximum = eq.Available;
                    numQty.Value = 1;
                }
            }
            cboE.SelectedIndexChanged += (s, e) => UpdateStockDisplay();
            UpdateStockDisplay();

            Button btnCancel = new Button
            {
                Text = "Cancel",
                BackColor = Color.FromArgb(230, 233, 237),
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(145, 345),
                Size = new Size(125, 42),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => modal.Close();

            Button btnConfirm = new Button
            {
                Text = "Confirm Borrow",
                BackColor = BlueAccent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(285, 345),
                Size = new Size(185, 42),
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;

            btnConfirm.Click += (s, e) =>
            {
                if (cboB.SelectedItem is not BorrowerRecord borrower || cboE.SelectedItem is not Equipment eq) return;
                int qty = (int)numQty.Value;

                if (qty > eq.Available)
                {
                    MessageBox.Show("Insufficient stock available.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                eq.Available -= qty;
                if (eq.Available == 0) eq.Status = "Unavailable";

                int nextTxId = SharedTransactions.Count == 0 ? 1001 : SharedTransactions.Max(t => t.TransactionID) + 1;
                SharedTransactions.Add(new BorrowTransactionRecord
                {
                    TransactionID = nextTxId,
                    BorrowerID = borrower.BorrowerID,
                    BorrowerNumber = borrower.BorrowerNumber,
                    BorrowerName = borrower.FullName,
                    EquipmentID = eq.EquipmentID,
                    EquipmentName = eq.EquipmentName,
                    Qty = qty,
                    TransactionType = "Borrow",
                    DateBorrowed = DateTime.Today,
                    DueDate = dtpDue.Value.Date,
                    Status = dtpDue.Value.Date < DateTime.Today ? "Overdue" : "Borrowed",
                    EquipmentCondition = eq.Condition
                });

                RefreshDashboard();
                LoadAllEquipment();
                modal.DialogResult = DialogResult.OK;
                modal.Close();

                MessageBox.Show($"Successfully lent {qty}x {eq.EquipmentName} to {borrower.FullName}!\nTransaction ID: TX-{nextTxId}", "Borrow Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            modal.Controls.AddRange(new Control[] { lblB, cboB, lblE, cboE, lblStock, lblQ, numQty, lblDue, dtpDue, btnCancel, btnConfirm });
            modal.ShowDialog(this);
        }

        private void btnReturns_Click(object sender, EventArgs e)
        {
            ShowPage(pnlReturnsPage, btnReturns);
            RefreshReturnsGrid();
        }

        private void RefreshReturnsGrid()
        {
            foreach (var tx in SharedTransactions.Where(t => t.DateReturned == null))
            {
                tx.Status = tx.IsOverdue() ? "Overdue" : "Borrowed";
            }

            string keyword = GetSearchText(txtSearchReturns);
            string statusFilter = cmbReturnStatus.SelectedItem?.ToString() ?? "All Statuses";

            var filtered = SharedTransactions.Where(t =>
            {
                bool matchesKeyword = string.IsNullOrEmpty(keyword) ||
                    t.TransactionID.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.BorrowerNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.BorrowerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.EquipmentName.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                bool matchesStatus = statusFilter == "All Statuses" || t.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase);
                return matchesKeyword && matchesStatus;
            }).OrderByDescending(t => t.TransactionID).ToList();

            dgvReturns.Rows.Clear();
            foreach (var t in filtered)
            {
                dgvReturns.Rows.Add(
                    t.TransactionID,
                    t.BorrowerNumber,
                    t.BorrowerName,
                    $"{t.EquipmentName} (x{t.Qty})",
                    t.DateBorrowed.ToString("yyyy-MM-dd"),
                    t.DueDate.ToString("yyyy-MM-dd"),
                    t.DateReturned.HasValue ? t.DateReturned.Value.ToString("yyyy-MM-dd") : "Pending",
                    t.Status,
                    t.EquipmentCondition
                );
            }
        }

        private void btnSearchReturns_Click(object sender, EventArgs e) => RefreshReturnsGrid();

        private void btnProcessReturn_Click(object sender, EventArgs e)
        {
            if (dgvReturns.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrowing record to process return.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int txId = Convert.ToInt32(dgvReturns.SelectedRows[0].Cells["colReturnBorrowingID"].Value);
            var tx = SharedTransactions.FirstOrDefault(t => t.TransactionID == txId);
            if (tx == null) return;

            if (tx.DateReturned.HasValue)
            {
                MessageBox.Show("This transaction has already been returned.", "Already Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using Form modal = CreateStyledModal($"Process Return — TX-{tx.TransactionID}", 490, 415);

            Label lblSummary = new Label
            {
                Text = $"Borrower: {tx.BorrowerName} ({tx.BorrowerNumber})\n" +
                       $"Equipment: {tx.EquipmentName} (Qty: {tx.Qty})\n" +
                       $"Borrowed: {tx.DateBorrowed:yyyy-MM-dd}  |  Due Date: {tx.DueDate:yyyy-MM-dd}",
                Font = new Font("Segoe UI", 9.75F),
                Location = new Point(25, 22),
                Size = new Size(440, 68)
            };

            Label lblRetDate = new Label { Text = "Actual Return Date:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(25, 100), AutoSize = true };
            DateTimePicker dtpRet = new DateTimePicker { Format = DateTimePickerFormat.Short, MinDate = tx.DateBorrowed, Value = DateTime.Today, Location = new Point(25, 126), Width = 210 };

            Label lblCond = new Label { Text = "Equipment Return Condition:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(25, 168), AutoSize = true };
            ComboBox cmbCond = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(25, 194), Width = 435 };
            cmbCond.Items.AddRange(new object[] { "Good (Returned)", "Returned with Damage", "Incomplete Return" });
            cmbCond.SelectedIndex = 0;

            Label lblPenaltyBox = new Label
            {
                BackColor = Color.FromArgb(255, 244, 229),
                ForeColor = Color.FromArgb(140, 75, 0),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(10),
                Location = new Point(25, 240),
                Size = new Size(435, 70)
            };

            void UpdatePenaltyPreview()
            {
                int daysLate = tx.GetDaysOverdue(dtpRet.Value);
                decimal fee = tx.ComputePenalty(dtpRet.Value);
                lblPenaltyBox.Text = daysLate > 0
                    ? $"OVERDUE ALERT: {daysLate} day(s) late!\nComputed Late Penalty Fee: ₱{fee:N2} (₱100.00/day)"
                    : "STATUS: Returned On Time\nComputed Late Penalty Fee: ₱0.00";
            }
            dtpRet.ValueChanged += (s, ev) => UpdatePenaltyPreview();
            UpdatePenaltyPreview();

            Button btnCancel = new Button
            {
                Text = "Cancel",
                BackColor = Color.FromArgb(230, 233, 237),
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(135, 345),
                Size = new Size(125, 42),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, ev) => modal.Close();

            Button btnComplete = new Button
            {
                Text = "Complete Return",
                BackColor = GreenAction,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(275, 345),
                Size = new Size(185, 42),
                Cursor = Cursors.Hand
            };
            btnComplete.FlatAppearance.BorderSize = 0;

            btnComplete.Click += (s, ev) =>
            {
                DateTime retDate = dtpRet.Value.Date;
                decimal finalFee = tx.ComputePenalty(retDate);
                string condChoice = cmbCond.Text;

                tx.DateReturned = retDate;
                tx.TransactionType = "Return";
                tx.PenaltyFee = finalFee;

                if (condChoice.Contains("Damage"))
                {
                    tx.Status = "Returned with Damage";
                    tx.EquipmentCondition = "Damaged";
                }
                else if (condChoice.Contains("Incomplete"))
                {
                    tx.Status = "Incomplete Return";
                    tx.EquipmentCondition = "Incomplete";
                }
                else
                {
                    tx.Status = "Returned";
                    tx.EquipmentCondition = "Good";
                }

                var eq = SharedEquipments.FirstOrDefault(item => item.EquipmentID == tx.EquipmentID);
                if (eq != null)
                {
                    eq.Available = Math.Min(eq.Quantity, eq.Available + tx.Qty);
                    eq.Condition = tx.EquipmentCondition;
                    if (eq.Available > 0) eq.Status = "Available";
                }

                RefreshReturnsGrid();
                RefreshDashboard();
                LoadAllEquipment();

                modal.DialogResult = DialogResult.OK;
                modal.Close();

                MessageBox.Show(
                    $"Equipment returned successfully!\nStatus: {tx.Status}\nLate Penalty Collected: ₱{finalFee:N2}",
                    "Return Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            modal.Controls.AddRange(new Control[] { lblSummary, lblRetDate, dtpRet, lblCond, cmbCond, lblPenaltyBox, btnCancel, btnComplete });
            modal.ShowDialog(this);
        }

        private void btnViewReturnDetails_Click(object sender, EventArgs e)
        {
            if (dgvReturns.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to view details.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int txId = Convert.ToInt32(dgvReturns.SelectedRows[0].Cells["colReturnBorrowingID"].Value);
            var tx = SharedTransactions.FirstOrDefault(t => t.TransactionID == txId);
            if (tx != null) ShowTransactionDetailPopup(tx);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowPage(pnlHistoryPage, btnHistory);
            RefreshHistoryGrid();
        }

        private void RefreshHistoryGrid()
        {
            string keyword = GetSearchText(txtSearchHistory);
            string typeFilter = cmbHistoryType.SelectedItem?.ToString() ?? "All Transactions";
            bool filterByDate = dtpHistoryDate.Checked;
            DateTime selectedDate = dtpHistoryDate.Value.Date;

            var filtered = SharedTransactions.Where(t =>
            {
                bool matchesKeyword = string.IsNullOrEmpty(keyword) ||
                    t.TransactionID.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.BorrowerNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.BorrowerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.EquipmentName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.Status.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                bool matchesType = typeFilter == "All Transactions" || t.TransactionType.Equals(typeFilter, StringComparison.OrdinalIgnoreCase);

                bool matchesDate = !filterByDate ||
                    t.DateBorrowed.Date == selectedDate ||
                    (t.DateReturned.HasValue && t.DateReturned.Value.Date == selectedDate);

                return matchesKeyword && matchesType && matchesDate;
            }).OrderByDescending(t => t.TransactionID).ToList();

            dgvHistory.Rows.Clear();
            foreach (var t in filtered)
            {
                dgvHistory.Rows.Add(
                    $"TX-{t.TransactionID}",
                    t.BorrowerNumber,
                    t.BorrowerName,
                    $"{t.EquipmentName} (x{t.Qty})",
                    t.TransactionType,
                    (t.DateReturned ?? t.DateBorrowed).ToString("yyyy-MM-dd"),
                    t.DueDate.ToString("yyyy-MM-dd"),
                    t.Status
                );
            }

            lblHistoryTableTitle.Text = $"Transaction History ({filtered.Count} record{(filtered.Count == 1 ? "" : "s")})";
        }

        private void btnSearchHistory_Click(object sender, EventArgs e) => RefreshHistoryGrid();

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            txtSearchHistory.Text = txtSearchHistory.Tag as string ?? "";
            txtSearchHistory.ForeColor = Color.Gray;
            cmbHistoryType.SelectedIndex = 0;
            dtpHistoryDate.Checked = false;
            RefreshHistoryGrid();
        }

        private void btnViewHistoryDetails_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction from the table to inspect.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rawId = dgvHistory.SelectedRows[0].Cells["colHistoryID"].Value?.ToString() ?? "";
            if (int.TryParse(rawId.Replace("TX-", ""), out int txId))
            {
                var tx = SharedTransactions.FirstOrDefault(t => t.TransactionID == txId);
                if (tx != null) ShowTransactionDetailPopup(tx);
            }
        }

        private void ShowTransactionDetailPopup(BorrowTransactionRecord tx)
        {
            decimal currentOrFinalFee = tx.DateReturned.HasValue ? tx.PenaltyFee : tx.ComputePenalty();
            string returnedStr = tx.DateReturned.HasValue ? tx.DateReturned.Value.ToString("yyyy-MM-dd") : "Not yet returned";

            string details =
                $"Transaction ID: TX-{tx.TransactionID}\n" +
                $"Transaction Type: {tx.TransactionType}\n" +
                $"----------------------------------------\n" +
                $"Borrower: {tx.BorrowerName} ({tx.BorrowerNumber})\n" +
                $"Equipment: {tx.EquipmentName}\n" +
                $"Quantity: {tx.Qty}\n" +
                $"----------------------------------------\n" +
                $"Date Borrowed: {tx.DateBorrowed:yyyy-MM-dd}\n" +
                $"Due Date: {tx.DueDate:yyyy-MM-dd}\n" +
                $"Date Returned: {returnedStr}\n" +
                $"Status: {tx.Status}\n" +
                $"Equipment Condition: {tx.EquipmentCondition}\n" +
                $"Overdue Days: {tx.GetDaysOverdue()} day(s)\n" +
                $"Penalty Fee: ₱{currentOrFinalFee:N2}";

            MessageBox.Show(details, $"Transaction Details — TX-{tx.TransactionID}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Form CreateStyledModal(string title, int width, int height)
        {
            return new Form
            {
                Text = title,
                ClientSize = new Size(width, height),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.75F)
            };
        }

        private TextBox AddModalTextBox(Form parent, string label, int top, string defaultValue)
        {
            Label lbl = new Label { Text = label, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = TextDark, Location = new Point(25, top), AutoSize = true };
            TextBox tb = new TextBox { Text = defaultValue, Location = new Point(25, top + 24), Width = 430 };
            parent.Controls.Add(lbl);
            parent.Controls.Add(tb);
            return tb;
        }

        private ComboBox AddModalComboBox(Form parent, string label, int top, string[] items, string selectedValue)
        {
            Label lbl = new Label { Text = label, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = TextDark, Location = new Point(25, top), AutoSize = true };
            ComboBox cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(25, top + 24), Width = 430 };
            cb.Items.AddRange(items);
            cb.SelectedItem = items.Contains(selectedValue) ? selectedValue : items[0];
            parent.Controls.Add(lbl);
            parent.Controls.Add(cb);
            return cb;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void lnkAdminProfile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowPage(pnlAdminProfilePage, null);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => lnkAdminProfile_LinkClicked(sender, e);
        private void lblHeaderSubtitle_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void pnlEquipmentForm_Paint(object sender, PaintEventArgs e) { }

        private void lblHeaderSubtitle_Click_1(object sender, EventArgs e) { }
    }

}
