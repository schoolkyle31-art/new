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
    public partial class Browse_Vehicle : Form
    {
        private void ResetButtons()
        {
            btnHome.BackColor = Color.Gray;
            btnBrowseVehicle.BackColor = Color.Gray;
            btnNotif.BackColor = Color.Gray;
            btnProfile.BackColor = Color.Gray;

        }
        private void SetActiveButton(Button activeBtn)
        {
            ResetButtons();
            activeBtn.BackColor = Color.DodgerBlue; // active color
        }
        public Browse_Vehicle()
        {
            InitializeComponent();
        }

        private void Browse_Vehicle_Load(object sender, EventArgs e)
        {
            btnBrowseVehicle.BackColor = Color.Gray;

        }

        
        private void btnCars_Click(object sender, EventArgs e)
        {
           
            Car f = new Car();
            this.Hide();
            f.Show();
       
           
        }

        private void btnMotorcycle_Click(object sender, EventArgs e)
        {

            Motorcycle g = new Motorcycle();
            this.Hide();
            g.Show();

        }

        private void btnVan_Click(object sender, EventArgs e)
        {
            van h = new van();
            this.Hide();
            h.Show();
           
        }

        private void btnTruck_Click(object sender, EventArgs e)
        {

            Pick_up i = new Pick_up();
            this.Hide();
            i.Show();
            

        }

        private void btnBrowseVehicle_Click(object sender, EventArgs e)
        {
            Browse_Vehicle b = new Browse_Vehicle();
            b.Show();
        }

     

        private void btnNotif_Click(object sender, EventArgs e)
        {
            Notification d = new Notification();
            this.Hide();
            d.Show();
            
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home a = new Home();
            this.Hide();
            a.Show();
            
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile z = new Profile();
            this.Hide();
            z.Show();
            
        }
    }
}
