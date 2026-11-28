namespace BorrowEase
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            // Show Dashboard first
            pnlDashboardPage.Visible = true;
            pnlEquipmentPage.Visible = false;

            SetActiveNavigation(btnDashboard);

            // Make sure Dashboard controls are visible
            pnlTotalEquipment.Visible = true;
            pnlAvailableEquipment.Visible = true;
            pnlBorrowedEquipment.Visible = true;
            pnlOverdueEquipment.Visible = true;
            pnlRecentRecords.Visible = true;

            lblDashboardTitle.Visible = true;
            lblDashboardSubtitle.Visible = true;
        }

        private void SetActiveNavigation(Button activeButton)
        {
            // Normal sidebar button color
            Color normalColor = Color.FromArgb(21, 43, 68);

            // Selected sidebar button color
            Color activeColor = Color.FromArgb(40, 107, 170);

            // Reset all sidebar buttons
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

            // Highlight the currently selected page
            activeButton.BackColor = activeColor;
            activeButton.ForeColor = Color.White;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            pnlEquipmentPage.Visible = false;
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

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            pnlDashboardPage.Visible = false;
            pnlEquipmentPage.Visible = true;

            pnlEquipmentPage.BringToFront();

            SetActiveNavigation(btnEquipment);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlEquipmentPage.Visible = false;
            pnlDashboardPage.Visible = true;

            pnlDashboardPage.BringToFront();

            SetActiveNavigation(btnDashboard);
        }
    }
}
