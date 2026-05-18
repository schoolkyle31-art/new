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
    public partial class van : Form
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
        public van()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home a = new Home();
            
            a.Show();
            this.Hide();
        }

        private void btnBrowseVehicle_Click(object sender, EventArgs e)
        {
            Browse_Vehicle b = new Browse_Vehicle();
        
            b.Show();
            this.Hide();
        }

       

        private void btnNotif_Click(object sender, EventArgs e)
        {

            Notification d = new Notification();
            
            d.Show();
            this.Hide();
        }

        private void btnCars_Click(object sender, EventArgs e)
        {

            Car f = new Car();
            
            f.Show();
            this.Hide();
        }

        private void btnMotorcycle_Click(object sender, EventArgs e)
        {
            Motorcycle g = new Motorcycle();
           
            g.Show();
            this.Hide();
        }

        private void btnVan_Click(object sender, EventArgs e)
        {
            van h = new van();
            h.Show();
        }

        private void btnTruck_Click(object sender, EventArgs e)
        {

            Pick_up i = new Pick_up();

            i.Show();
            this.Hide();


        }

        private void van_Load(object sender, EventArgs e)
        {
            btnVan.BackColor = Color.DarkGoldenrod;
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile z = new Profile();
            z.Show();
            this.Hide();
        }
    }
}
