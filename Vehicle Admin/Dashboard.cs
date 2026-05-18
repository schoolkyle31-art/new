using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Vehicle_Admin
{
    public partial class frmDashboard : Form
    {
        // 1. Define your connection string (update the path if necessary)
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\canny\OneDrive\Documents\Vehicle Admin\.Ghosting Express Database.mdb";

        public frmDashboard()
        {
            InitializeComponent();
        }

     
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void llblBookings_Click(object sender, EventArgs e) { }

        private void lblRentals_Click(object sender, EventArgs e)
        {
            frmRentals rentalsForm = new frmRentals();
            rentalsForm.Tag = this; // Save reference to this dashboard
            rentalsForm.Show();     // Show the rentals window modelessly
            this.Hide();            // Hide this dashboard window background
        }

        private void lblVehicles_Click(object sender, EventArgs e)
        {
            frmVehicles vehiclesForm = new frmVehicles();
            vehiclesForm.Tag = this;
            vehiclesForm.Show();
            this.Hide();
        }

        private void llblCustomers_Click(object sender, EventArgs e)
        {
            frmCustomer customersForm = new frmCustomer();
            customersForm.Tag = this;
            customersForm.Show();
            this.Hide();
        }

        private void lblReports_Click(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.Tag = this;
            reportsForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmVehicles vehiclesForm = new frmVehicles();
            vehiclesForm.Tag = this;
            vehiclesForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmRentals rentalsForm = new frmRentals();
            rentalsForm.Tag = this;
            rentalsForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmCustomer customerForm = new frmCustomer();
            customerForm.Tag = this;
            customerForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.Tag = this;
            reportsForm.Show();
            this.Hide();
        }

        private void lblTotalVehicles_Click(object sender, EventArgs e)
        {

        }

        private void lblAvailable_Click(object sender, EventArgs e)
        {

        }
    }
}
