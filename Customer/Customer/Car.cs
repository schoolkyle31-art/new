using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer
{
    public partial class Car : Form
    {
        private void ResetButtons()
        {
            btnCars.BackColor = Color.DarkGoldenrod;
            btnMotorcycle.BackColor = Color.DarkGoldenrod;
            btnVan.BackColor = Color.DarkGoldenrod;
            btnTruck.BackColor = Color.DarkGoldenrod;

        }
        private void SetActiveButton(Button activeBtn)
        {
            ResetButtons();
            activeBtn.BackColor = Color.DodgerBlue; // active color
        }
        public Car()
        {
            InitializeComponent();
        }

        private void Car_Load(object sender, EventArgs e)
        {
            btnCars.BackColor = Color.DarkGoldenrod;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {

            Home a = new Home();
            a.ShowDialog();
        }

        private void btnBrowseVehicle_Click(object sender, EventArgs e)
        {
            Browse_Vehicle b = new Browse_Vehicle();
            b.ShowDialog();
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {

            Booking_Form c = new Booking_Form();
            c.ShowDialog();
        }
        

        private void btnNotif_Click(object sender, EventArgs e)
        {
            Notification d = new Notification();
            d.ShowDialog();
        }

        private void btnCars_Click(object sender, EventArgs e)
        {
            Car f = new Car();
            f.ShowDialog();
        }

        private void btnMotorcycle_Click(object sender, EventArgs e)
        {
            Motorcycle g = new Motorcycle();
            g.ShowDialog();
        }

        private void btnVan_Click(object sender, EventArgs e)
        {
           van h = new van();
            h.ShowDialog();
        }

        private void btnTruck_Click(object sender, EventArgs e)
        {
             Pick_up i = new Pick_up();
            i.ShowDialog();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile z = new Profile();
            z.Show();
            this.Hide();
        }
    }
}
