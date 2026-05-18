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
    public partial class Notification : Form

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
        
        
        public Notification()
        {
            InitializeComponent();

        }

        private void Notification_Load(object sender, EventArgs e)
        {
            btnNotif.BackColor = Color.Gray;

        }

        

        private void btnBrowseVehicle_Click(object sender, EventArgs e)
        {
            Browse_Vehicle b = new Browse_Vehicle();
            this.Hide();
            b.Show();
            this.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home a = new Home();
            this.Hide();
            a.Show();
            this.Show();

        }

        private void btnBookings_Click(object sender, EventArgs e)
        {

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile z = new Profile();
            this.Hide();
            z.Show();
            this.Show();


        }
    }
}
