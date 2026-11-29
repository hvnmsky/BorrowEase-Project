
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
        private BindingList<Equipment> equipmentList =
            new BindingList<Equipment>();

        private BindingSource equipmentBindingSource =
            new BindingSource();

        private int editingEquipmentId = -1;

        public MainForm()
        {
            InitializeComponent();

            SetupEquipmentTable();

            // Connect Add Equipment buttons
            btnSaveNewEquipment.Click -= btnSaveNewEquipment_Click;
            btnSaveNewEquipment.Click += btnSaveNewEquipment_Click;

            btnCancelAddEquipment.Click -= btnCancelAddEquipment_Click;
            btnCancelAddEquipment.Click += btnCancelAddEquipment_Click;

            // Connect Edit Equipment buttons
            btnSaveEditedEquipment.Click -= btnSaveEditedEquipment_Click;
            btnSaveEditedEquipment.Click += btnSaveEditedEquipment_Click;

            btnCancelEditEquipment.Click -= btnCancelEditEquipment_Click;
            btnCancelEditEquipment.Click += btnCancelEditEquipment_Click;

            // Show Dashboard first
            pnlDashboardPage.Visible = true;
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            // Hide both equipment forms initially
            pnlAddEquipmentForm.Visible = false;
            pnlEquipmentForm.Visible = false;

            SetActiveNavigation(btnDashboard);

            // Dashboard controls
            pnlTotalEquipment.Visible = true;
            pnlAvailableEquipment.Visible = true;
            pnlBorrowedEquipment.Visible = true;
            pnlOverdueEquipment.Visible = true;
            pnlRecentRecords.Visible = true;

            lblDashboardTitle.Visible = true;
            lblDashboardSubtitle.Visible = true;
        }

        // EQUIPMENT CLASS
        public class Equipment
        {
            public int EquipmentID { get; set; }
            public string EquipmentName { get; set; } = "";
            public string Category { get; set; } = "";
            public int Quantity { get; set; }
            public string Status { get; set; } = "";
        }

        // SETUP EQUIPMENT TABLE
        private void SetupEquipmentTable()
        {
            equipmentList.Clear();

            // Sample equipment records
            equipmentList.Add(new Equipment
            {
                EquipmentID = 1,
                EquipmentName = "Laptop",
                Category = "Electronics",
                Quantity = 10,
                Status = "Available"
            });

            equipmentList.Add(new Equipment
            {
                EquipmentID = 2,
                EquipmentName = "Projector",
                Category = "Electronics",
                Quantity = 5,
                Status = "Available"
            });

            equipmentList.Add(new Equipment
            {
                EquipmentID = 3,
                EquipmentName = "Extension Cord",
                Category = "Accessories",
                Quantity = 8,
                Status = "Available"
            });

            equipmentBindingSource.DataSource = equipmentList;

            dgvEquipment.DataSource = null;
            dgvEquipment.Columns.Clear();

            dgvEquipment.AutoGenerateColumns = true;
            dgvEquipment.DataSource = equipmentBindingSource;

            dgvEquipment.ReadOnly = true;
            dgvEquipment.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEquipment.MultiSelect = false;
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.AllowUserToDeleteRows = false;
            dgvEquipment.AllowUserToResizeRows = false;

            dgvEquipment.BackgroundColor = Color.White;
            dgvEquipment.BorderStyle = BorderStyle.None;
            dgvEquipment.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEquipment.GridColor =
                Color.FromArgb(230, 233, 237);

            dgvEquipment.EnableHeadersVisualStyles = false;
            dgvEquipment.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(21, 43, 68);
            dgvEquipment.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvEquipment.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.75F, FontStyle.Bold);

            dgvEquipment.ColumnHeadersHeight = 45;
            dgvEquipment.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvEquipment.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.75F, FontStyle.Regular);
            dgvEquipment.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 51, 51);
            dgvEquipment.DefaultCellStyle.BackColor = Color.White;
            dgvEquipment.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 235, 250);
            dgvEquipment.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(21, 43, 68);

            dgvEquipment.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            dgvEquipment.RowTemplate.Height = 40;

            dgvEquipment.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvEquipment.Columns["EquipmentID"].HeaderText =
                "Equipment ID";
            dgvEquipment.Columns["EquipmentName"].HeaderText =
                "Equipment Name";
            dgvEquipment.Columns["Category"].HeaderText =
                "Category";
            dgvEquipment.Columns["Quantity"].HeaderText =
                "Quantity";
            dgvEquipment.Columns["Status"].HeaderText =
                "Status";

            dgvEquipment.Columns["EquipmentID"].FillWeight = 80;
            dgvEquipment.Columns["EquipmentName"].FillWeight = 160;
            dgvEquipment.Columns["Category"].FillWeight = 120;
            dgvEquipment.Columns["Quantity"].FillWeight = 70;
            dgvEquipment.Columns["Status"].FillWeight = 100;

            dgvEquipment.Columns["EquipmentID"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvEquipment.Columns["Quantity"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        // SEARCH EQUIPMENT
        private void SearchEquipment()
        {
            string keyword = txtSearchEquipment.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                equipmentBindingSource.DataSource = equipmentList;
                equipmentBindingSource.ResetBindings(false);
                return;
            }

            var filtered = equipmentList
                .Where(item =>
                    item.EquipmentName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||

                    item.Category.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||

                    item.Status.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||

                    item.EquipmentID.ToString().Contains(keyword) ||

                    item.Quantity.ToString().Contains(keyword))
                .ToList();

            equipmentBindingSource.DataSource = filtered;
            equipmentBindingSource.ResetBindings(false);
        }

        // LOAD ALL EQUIPMENT
        private void LoadAllEquipment()
        {
            equipmentBindingSource.DataSource = equipmentList;
            equipmentBindingSource.ResetBindings(false);
        }

        // SHOW EQUIPMENT LIST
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

        // NAVIGATION BUTTON STYLING
        private void SetActiveNavigation(Button activeButton)
        {
            Color normalColor = Color.FromArgb(21, 43, 68);
            Color activeColor = Color.FromArgb(40, 107, 170);

            Button[] navigationButtons =
            {
                btnDashboard,
                btnEquipment,
                btnBorrowers,
                btnReturns,
                btnHistory
            };

            foreach (Button button in navigationButtons)
            {
                button.BackColor = normalColor;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }

            activeButton.BackColor = activeColor;
            activeButton.ForeColor = Color.White;
        }

        // MAIN FORM LOAD
        private void MainForm_Load(object sender, EventArgs e)
        {
            pnlDashboardPage.Visible = true;
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            pnlAddEquipmentForm.Visible = false;
            pnlEquipmentForm.Visible = false;

            SetActiveNavigation(btnDashboard);
        }

        private void lblHeaderSubtitle_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        // DASHBOARD
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            pnlDashboardPage.Visible = true;
            pnlDashboardPage.BringToFront();

            SetActiveNavigation(btnDashboard);
        }

        // EQUIPMENT PAGE
        private void btnEquipment_Click(object sender, EventArgs e)
        {
            pnlDashboardPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            pnlEquipmentPage.Visible = true;
            pnlEquipmentPage.BringToFront();

            ShowEquipmentList();

            SetActiveNavigation(btnEquipment);
        }

        // SEARCH BUTTON
        private void btnSearchEquipment_Click(object sender, EventArgs e)
        {
            SearchEquipment();
        }

        private void btnSearchEquipment_Click_1(object sender, EventArgs e)
        {
            SearchEquipment();
        }

        // ADD EQUIPMENT BUTTON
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
            cmbAddEquipmentCategory.SelectedIndex = -1;
            numAddEquipmentQuantity.Value = 1;
            cmbAddEquipmentStatus.SelectedIndex = -1;

            pnlAddEquipmentForm.Visible = true;
            pnlAddEquipmentForm.BringToFront();
        }

        // SAVE NEW EQUIPMENT
        private void btnSaveNewEquipment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddEquipmentName.Text) ||
                cmbAddEquipmentCategory.SelectedIndex == -1 ||
                cmbAddEquipmentStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all equipment fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int newId = equipmentList.Count == 0
                ? 1
                : equipmentList.Max(item => item.EquipmentID) + 1;

            equipmentList.Add(new Equipment
            {
                EquipmentID = newId,
                EquipmentName = txtAddEquipmentName.Text.Trim(),
                Category = cmbAddEquipmentCategory.Text,
                Quantity = (int)numAddEquipmentQuantity.Value,
                Status = cmbAddEquipmentStatus.Text
            });

            ShowEquipmentList();

            MessageBox.Show(
                "Equipment added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // CANCEL ADD EQUIPMENT
        private void btnCancelAddEquipment_Click(object sender, EventArgs e)
        {
            ShowEquipmentList();
        }

        // EDIT EQUIPMENT BUTTON
        private void btnEditEquipment_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an equipment record to edit.",
                    "No Equipment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Equipment selectedEquipment =
                dgvEquipment.SelectedRows[0].DataBoundItem as Equipment;

            if (selectedEquipment == null)
            {
                MessageBox.Show(
                    "Unable to retrieve the selected equipment.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            editingEquipmentId = selectedEquipment.EquipmentID;

            // Fill Edit Equipment fields
            txtEditEquipmentName.Text =
                selectedEquipment.EquipmentName;

            cmbEditEquipmentCategory.Text =
                selectedEquipment.Category;

            numEditEquipmentQuantity.Value =
                selectedEquipment.Quantity;

            cmbEditEquipmentStatus.Text =
                selectedEquipment.Status;

            // Hide Equipment list
            txtSearchEquipment.Visible = false;
            btnSearchEquipment.Visible = false;
            btnAddEquipment.Visible = false;
            btnEditEquipment.Visible = false;
            btnDeleteEquipment.Visible = false;
            dgvEquipment.Visible = false;

            // Hide Add panel
            pnlAddEquipmentForm.Visible = false;

            // Show Edit panel
            pnlEquipmentForm.Visible = true;
            pnlEquipmentForm.BringToFront();
        }

        // SAVE EDITED EQUIPMENT
        private void btnSaveEditedEquipment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditEquipmentName.Text) ||
                cmbEditEquipmentCategory.SelectedIndex == -1 ||
                cmbEditEquipmentStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all equipment fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Equipment selectedEquipment = equipmentList.FirstOrDefault(
                item => item.EquipmentID == editingEquipmentId);

            if (selectedEquipment == null)
            {
                MessageBox.Show(
                    "The selected equipment could not be found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            selectedEquipment.EquipmentName =
                txtEditEquipmentName.Text.Trim();

            selectedEquipment.Category =
                cmbEditEquipmentCategory.Text;

            selectedEquipment.Quantity =
                (int)numEditEquipmentQuantity.Value;

            selectedEquipment.Status =
                cmbEditEquipmentStatus.Text;

            editingEquipmentId = -1;

            ShowEquipmentList();

            MessageBox.Show(
                "Equipment updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // CANCEL EDIT EQUIPMENT
        private void btnCancelEditEquipment_Click(object sender, EventArgs e)
        {
            editingEquipmentId = -1;
            ShowEquipmentList();
        }

        // DELETE EQUIPMENT
        private void btnDeleteEquipment_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an equipment record to delete.",
                    "No Equipment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Equipment selectedEquipment =
                dgvEquipment.SelectedRows[0].DataBoundItem as Equipment;

            if (selectedEquipment == null)
            {
                MessageBox.Show(
                    "Unable to retrieve the selected equipment.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " +
                selectedEquipment.EquipmentName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                equipmentList.Remove(selectedEquipment);

                LoadAllEquipment();

                MessageBox.Show(
                    "Equipment deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // BORROWERS
        private void btnBorrowers_Click(object sender, EventArgs e)
        {
            pnlDashboardPage.Visible = false;
            pnlEquipmentPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            pnlBorrowersPage.Visible = true;
            pnlBorrowersPage.BringToFront();

            SetActiveNavigation(btnBorrowers);
        }

        // RETURNS
        private void btnReturns_Click(object sender, EventArgs e)
        {
            pnlDashboardPage.Visible = false;
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlHistoryPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            pnlReturnsPage.Visible = true;
            pnlReturnsPage.BringToFront();

            SetActiveNavigation(btnReturns);
        }

        // HISTORY
        private void btnHistory_Click(object sender, EventArgs e)
        {
            pnlDashboardPage.Visible = false;
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlAdminProfilePage.Visible = false;

            pnlHistoryPage.Visible = true;
            pnlHistoryPage.BringToFront();

            SetActiveNavigation(btnHistory);
        }

        // LOGOUT
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // ADMIN PROFILE
        private void lnkAdminProfile_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            pnlDashboardPage.Visible = false;
            pnlEquipmentPage.Visible = false;
            pnlBorrowersPage.Visible = false;
            pnlReturnsPage.Visible = false;
            pnlHistoryPage.Visible = false;

            pnlAdminProfilePage.Visible = true;
            pnlAdminProfilePage.BringToFront();
        }

        // FIX FOR DESIGNER EVENT NAME
        private void linkLabel1_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            lnkAdminProfile_LinkClicked(sender, e);
        }

        // EQUIPMENT PANEL PAINT
        private void pnlEquipmentForm_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
