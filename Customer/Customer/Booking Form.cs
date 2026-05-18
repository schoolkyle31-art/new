using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Customer
{
    public partial class Booking_Form : Form
    {
        private string vehicleName;



        public Booking_Form(string vehicle)
        {
            InitializeComponent();

            vehicleName = vehicle;
        }
        public Booking_Form()
        {
            InitializeComponent();
        }
     
        private void button2_Click(object sender, EventArgs e)
        {
            Home a = new Home();
            a.Show();
        }

          

        private void Booking_Form_Load(object sender, EventArgs e)
        {
            
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            confirm_booking form = new confirm_booking();
            form.Show();

            
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
        

    }
}

