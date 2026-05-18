using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Customer
{
    public partial class Login : Form
    {
        string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\User\\Desktop\\CLAIRE\\bastadatabase.mdb";
        private OleDbConnection con;




        public Login()
        {
            InitializeComponent();
            con = new OleDbConnection(connectionString);
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;


            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM tbl_Customers WHERE Username = ? AND Password = ?";

                using (OleDbCommand loginCom = new OleDbCommand(query, con))
                {
                    loginCom.Parameters.AddWithValue("?", user);
                    loginCom.Parameters.AddWithValue("?", pass);

                    int count = Convert.ToInt32(loginCom.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login Successful!");

                        Home home = new Home();
                        home.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Create l = new Create();
            l.StartPosition = FormStartPosition.CenterScreen;
            l.Show();
            l.BringToFront();
        }


    }
}