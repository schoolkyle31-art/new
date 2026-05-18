using System;
using System.Windows.Forms;

namespace Vehicle_Admin
{
    public partial class frmVehicles : Form
    {
        public frmVehicles()
        {
            InitializeComponent();
        }

        private void Bookings_Load(object sender, EventArgs e)
        {


        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            frmDashboard dashboard = new frmDashboard();
            dashboard.ShowDialog();
        }

        private void lblRentals_Click(object sender, EventArgs e)
        {
            frmRentals rentalsForm = new frmRentals();
            rentalsForm.ShowDialog();
        }

        private void llblCustomers_Click(object sender, EventArgs e)
        {
            frmCustomer customersForm = new frmCustomer();
            customersForm.ShowDialog();
        }

        private void lblReports_Click(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtYear.Clear();
            txtVehicleName.Clear();
            txtPrice.Clear();
            txtPlateNo.Clear();
            txtModel.Clear();
            txtBrand.Clear();
            cmbStats.Items.Clear();
        }
    }
}
