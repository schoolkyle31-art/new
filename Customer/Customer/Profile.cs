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
    public partial class Profile : Form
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
        public Profile()
        {
            InitializeComponent();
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
        }

        private void btnNotif_Click(object sender, EventArgs e)
        {
            Notification d = new Notification();

            d.Show();
            this.Hide();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile z = new Profile();
            z.Show();
            this.Hide();
        }

        private void Profile_Load(object sender, EventArgs e)
        {
            btnProfile.BackColor = Color.Gray;
        }
    }
}
