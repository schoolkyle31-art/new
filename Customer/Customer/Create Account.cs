using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Customer
{

    public partial class Create : Form

    {
        string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\User\\Desktop\\CLAIRE\\bastadatabase.mdb";
        private OleDbConnection con;
       


        public Create()
        {
            InitializeComponent();
            con = new OleDbConnection(connectionString);
        }

        private void Create_Account_Load(object sender, EventArgs e)
        {


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {

            try
            {
                string FullName = txtName.Text;
                string Contact = txtNumber.Text;
                DateTime birth = dptBirth.Value;
                string add = txtAddress.Text;
                string user = txtUsername.Text;
                string pass = txtPassword.Text;
                string license = txtNumber.Text;

                con.Open();

                OleDbCommand insertCom = new OleDbCommand(
                    "INSERT INTO tbl_Customers " +
                    "([FullName], [Phone], [Address], [LicenseNumber], [Password], [Username]) " +
                    "VALUES (?, ?, ?, ?, ?, ?)",
                    con);

                insertCom.Parameters.AddWithValue("?", FullName);
                insertCom.Parameters.AddWithValue("?", Contact);
                insertCom.Parameters.AddWithValue("?", add);
                insertCom.Parameters.AddWithValue("?", license);
                insertCom.Parameters.AddWithValue("?", pass);
                insertCom.Parameters.AddWithValue("?", user);
                insertCom.ExecuteNonQuery();

                MessageBox.Show("Account Created Successfully!");
                con.Close();
                Login log = new Login();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }

            Login p = new Login();
            p.Show();
            this.Hide();

        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Login p = new Login();
            p.Show();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void btnUploadPhoto_Click(object sender, EventArgs e)
        {
          
        }

        private void driverlicense_Click(object sender, EventArgs e)
        {

        }
    }
}
