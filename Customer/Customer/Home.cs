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
    public partial class Home : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Desktop\CLAIRE\bastadatabase.mdb;";

        public Home()
        {
            InitializeComponent();
        }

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
            activeBtn.BackColor = Color.DodgerBlue;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Home_Load(object sender, EventArgs e)
        {
            btnHome.BackColor = Color.Gray;
            LoadVehiclesFromDatabase();
        }

        private void LoadVehiclesFromDatabase()
        {
            string query = "SELECT [Vehicle Details], [Year] FROM tbl_Vehicles";

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            panelVehicle.Controls.Clear();

                            int cardCount = 0; // Track how many cards we've built

                            while (reader.Read())
                            {
                                string vehicleName = reader["Vehicle Details"].ToString();
                                string year = reader["Year"].ToString();
                                string infoText = "Year: " + year;

                                // Corrected: Arguments now match the method definition below
                                CreateVehicleCard(vehicleName, infoText, cardCount);
                                cardCount++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading data: " + ex.Message);
                    }
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHome);
            // Fixed: Removed spawning a new Home form inside the Home form itself to prevent infinite loop.
            LoadVehiclesFromDatabase();
        }

        private void btnBrowseVehicle_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnBrowseVehicle);
            Browse_Vehicle b = new Browse_Vehicle();
            this.Hide();
            b.Show();
        }

        private void btnNotif_Click(object sender, EventArgs e)
        {
            Notification d = new Notification();
            this.Hide();
            d.Show();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile z = new Profile();
            this.Hide();
            z.Show();
        }

        private void btnMclick_Click(object sender, EventArgs e)
        {
            Book("Honda Click125");
        }

        private void Book(string vehicleName)
        {
            Booking_Form book = new Booking_Form();
            book.Show();
        }

        private void btnCforester_Click(object sender, EventArgs e)
        {
            Book("Saburu Forester");
        }

        private void btnVgl_Click(object sender, EventArgs e)
        {
            Book("Toyota GL Grandia");
        }

        // Fixed: Added 'int index' parameters so the method signature matches your loop execution.
        private void CreateVehicleCard(string vehicleName, string price, int index)
        {
            Panel card = new Panel();
            card.Size = new Size(200, 260);
            card.BackColor = Color.FromKnownColor(KnownColor.InactiveCaptionText);
            card.Margin = new Padding(10);

            // Dynamic grid placement layout math (Assuming 3 columns fit inside panelVehicle width)
            int columns = 3;
            int xSpacing = 220; // card width (200) + gap (20)
            int ySpacing = 280; // card height (260) + gap (20)

            int row = index / columns;
            int col = index % columns;
            card.Location = new Point(col * xSpacing + 10, row * ySpacing + 10);

            PictureBox pic = new PictureBox();
            pic.Size = new Size(180, 120);
            pic.Location = new Point(10, 10);
            pic.BackColor = Color.DimGray;
            pic.SizeMode = PictureBoxSizeMode.StretchImage;

            Label lblName = new Label();
            lblName.Text = vehicleName;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(10, 140);
            lblName.AutoSize = true;

            Label lblPrice = new Label();
            lblPrice.Text = price;
            lblPrice.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblPrice.ForeColor = Color.LightGray;
            lblPrice.Location = new Point(10, 170);
            lblPrice.AutoSize = true;

            Button btnBook = new Button();
            btnBook.Text = "Book Now";
            btnBook.Size = new Size(180, 35);
            btnBook.Location = new Point(10, 210);
            btnBook.BackColor = Color.DarkGoldenrod;
            btnBook.ForeColor = Color.White;
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += (s, e) => { Book(vehicleName); };

            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(btnBook);

            panelVehicle.Controls.Add(card);
        }
    }
}