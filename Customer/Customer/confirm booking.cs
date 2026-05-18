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
    public partial class confirm_booking : Form
    {
        public confirm_booking()
        {
            InitializeComponent();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void confirm_booking_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Booking_Form back = new Booking_Form();
            back.Show();
        }

        private void btnDismiss_Click(object sender, EventArgs e)
        {
            Home a = new Home();
            a.Show();
        }
    }
}
