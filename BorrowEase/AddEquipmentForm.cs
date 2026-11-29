using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BorrowEase
{
    public partial class AddEquipmentForm : Form
    {
        public AddEquipmentForm()
        {
            InitializeComponent();

            // Equipment categories
            cmbCategory.Items.AddRange(new object[]
            {
        "Electronics",
        "Accessories",
        "Furniture",
        "Sports Equipment",
        "Other"
            });

            // Equipment status options
            cmbStatus.Items.AddRange(new object[]
            {
        "Available",
        "Unavailable",
        "Under Maintenance"
            });

            // Dropdown settings
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // Quantity settings
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 10000;
            numQuantity.Value = 1;

            // Default status
            cmbStatus.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Check equipment name
            if (string.IsNullOrWhiteSpace(txtEquipmentName.Text))
            {
                MessageBox.Show(
                    "Please enter the equipment name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtEquipmentName.Focus();
                return;
            }

            // Check category
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select an equipment category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cmbCategory.Focus();
                return;
            }

            // Check status
            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select an equipment status.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cmbStatus.Focus();
                return;
            }

            // Close the form and return the entered information
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public string EquipmentName => txtEquipmentName.Text.Trim();

        public string Category => cmbCategory.SelectedItem?.ToString() ?? "";

        public int Quantity => (int)numQuantity.Value;

        public string Status => cmbStatus.SelectedItem?.ToString() ?? "";
    }
}
