using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vehicle_Admin
{
    public partial class frmCustomer : Form
    {
        public frmCustomer()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            frmVehicles vehiclesForm = new frmVehicles();
            vehiclesForm.ShowDialog();
        }

        private void lblRentals_Click(object sender, EventArgs e)
        {
            frmRentals rentalsForm = new frmRentals();
            rentalsForm.ShowDialog();
        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            frmDashboard frmDashboard = new frmDashboard();
            frmDashboard.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void lblReports_Click(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.ShowDialog();
        }

        private void lblDrivers_Click(object sender, EventArgs e)
        {

        }

        private void llblCustomers_Click(object sender, EventArgs e)
        {

        }

        private void lblVehicles_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtAddress.Clear();
            txtContactNo.Clear();
            txtFname.Clear();
            txtLicense.Clear();
        }
    }
}
