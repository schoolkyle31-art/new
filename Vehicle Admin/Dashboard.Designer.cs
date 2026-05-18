namespace Vehicle_Admin
{
    partial class frmDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblReports = new System.Windows.Forms.Label();
            this.lblDrivers = new System.Windows.Forms.Label();
            this.llblCustomers = new System.Windows.Forms.Label();
            this.lblVehicles = new System.Windows.Forms.Label();
            this.lblRentals = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.gboxTotalVehicles = new System.Windows.Forms.GroupBox();
            this.lblRented = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
        
            this.gboxActiveRentals = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEndingToday = new System.Windows.Forms.Label();
            this.lblActiveRentals = new System.Windows.Forms.Label();
            this.gboxPendingApproval = new System.Windows.Forms.GroupBox();
            this.lblNeedsApproval = new System.Windows.Forms.Label();
            this.lblPendingApproval = new System.Windows.Forms.Label();
            this.gboxTotalIncome = new System.Windows.Forms.GroupBox();
            this.lblTotalTransactions = new System.Windows.Forms.Label();
            this.lblTotalIncome = new System.Windows.Forms.Label();
            this.rentalsBindingSource = new System.Windows.Forms.BindingSource(this.components);
           
            this.AddVehicle = new System.Windows.Forms.Button();
            this.NewRental = new System.Windows.Forms.Button();
            this.ViewReports = new System.Windows.Forms.Button();
            this.AddCustomer = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.button5 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.button7 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.button6 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.gboxTotalVehicles.SuspendLayout();
            this.gboxActiveRentals.SuspendLayout();
            this.gboxPendingApproval.SuspendLayout();
            this.gboxTotalIncome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rentalsBindingSource)).BeginInit();

            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.flowLayoutPanel3.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.flowLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.lblReports);
            this.panel1.Controls.Add(this.lblDrivers);
            this.panel1.Controls.Add(this.llblCustomers);
            this.panel1.Controls.Add(this.lblVehicles);
            this.panel1.Controls.Add(this.lblRentals);
            this.panel1.Controls.Add(this.lblDashboard);
            this.panel1.Location = new System.Drawing.Point(1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(153, 464);
            this.panel1.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Khaki;
            this.label7.Location = new System.Drawing.Point(22, 335);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 28);
            this.label7.TabIndex = 13;
            this.label7.Text = "Logout";
            // 
            // lblReports
            // 
            this.lblReports.AutoSize = true;
            this.lblReports.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports.ForeColor = System.Drawing.Color.Khaki;
            this.lblReports.Location = new System.Drawing.Point(22, 247);
            this.lblReports.Name = "lblReports";
            this.lblReports.Size = new System.Drawing.Size(72, 28);
            this.lblReports.TabIndex = 12;
            this.lblReports.Text = "Reports";
            this.lblReports.Click += new System.EventHandler(this.lblReports_Click);
            // 
            // lblDrivers
            // 
            this.lblDrivers.AutoSize = true;
            this.lblDrivers.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrivers.ForeColor = System.Drawing.Color.Khaki;
            this.lblDrivers.Location = new System.Drawing.Point(22, 202);
            this.lblDrivers.Name = "lblDrivers";
            this.lblDrivers.Size = new System.Drawing.Size(70, 28);
            this.lblDrivers.TabIndex = 11;
            this.lblDrivers.Text = "Drivers";
            // 
            // llblCustomers
            // 
            this.llblCustomers.AutoSize = true;
            this.llblCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.llblCustomers.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblCustomers.ForeColor = System.Drawing.Color.Khaki;
            this.llblCustomers.Location = new System.Drawing.Point(22, 158);
            this.llblCustomers.Name = "llblCustomers";
            this.llblCustomers.Size = new System.Drawing.Size(94, 28);
            this.llblCustomers.TabIndex = 10;
            this.llblCustomers.Text = "Customers";
            this.llblCustomers.Click += new System.EventHandler(this.llblCustomers_Click);
            // 
            // lblVehicles
            // 
            this.lblVehicles.AutoSize = true;
            this.lblVehicles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblVehicles.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehicles.ForeColor = System.Drawing.Color.Khaki;
            this.lblVehicles.Location = new System.Drawing.Point(22, 114);
            this.lblVehicles.Name = "lblVehicles";
            this.lblVehicles.Size = new System.Drawing.Size(74, 28);
            this.lblVehicles.TabIndex = 9;
            this.lblVehicles.Text = "Vehicles";
            this.lblVehicles.Click += new System.EventHandler(this.lblVehicles_Click);
            // 
            // lblRentals
            // 
            this.lblRentals.AutoSize = true;
            this.lblRentals.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentals.ForeColor = System.Drawing.Color.Khaki;
            this.lblRentals.Location = new System.Drawing.Point(22, 71);
            this.lblRentals.Name = "lblRentals";
            this.lblRentals.Size = new System.Drawing.Size(69, 28);
            this.lblRentals.TabIndex = 8;
            this.lblRentals.Text = "Rentals";
            this.lblRentals.Click += new System.EventHandler(this.lblRentals_Click);
            // 
            // lblDashboard
            // 
            this.lblDashboard.AutoSize = true;
            this.lblDashboard.BackColor = System.Drawing.Color.Yellow;
            this.lblDashboard.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(3)))), ((int)(((byte)(26)))));
            this.lblDashboard.Location = new System.Drawing.Point(22, 30);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(97, 28);
            this.lblDashboard.TabIndex = 7;
            this.lblDashboard.Text = "Dashboard";
            // 
            // gboxTotalVehicles
            // 
            this.gboxTotalVehicles.Controls.Add(this.lblRented);
            this.gboxTotalVehicles.Controls.Add(this.lblAvailable);
           
            this.gboxTotalVehicles.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.gboxTotalVehicles.ForeColor = System.Drawing.Color.Yellow;
            this.gboxTotalVehicles.Location = new System.Drawing.Point(168, 12);
            this.gboxTotalVehicles.Name = "gboxTotalVehicles";
            this.gboxTotalVehicles.Size = new System.Drawing.Size(140, 101);
            this.gboxTotalVehicles.TabIndex = 2;
            this.gboxTotalVehicles.TabStop = false;
            this.gboxTotalVehicles.Text = "Total Vehicles";
            // 
            // lblRented
            // 
            this.lblRented.AutoSize = true;
            this.lblRented.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.lblRented.ForeColor = System.Drawing.Color.Crimson;
            this.lblRented.Location = new System.Drawing.Point(6, 65);
            this.lblRented.Name = "lblRented";
            this.lblRented.Size = new System.Drawing.Size(26, 21);
            this.lblRented.TabIndex = 9;
            this.lblRented.Text = "00";
            // 
            // lblAvailable
            // 
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.lblAvailable.ForeColor = System.Drawing.Color.Lime;
            this.lblAvailable.Location = new System.Drawing.Point(6, 43);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(26, 21);
            this.lblAvailable.TabIndex = 8;
            this.lblAvailable.Text = "00";
            this.lblAvailable.Click += new System.EventHandler(this.lblAvailable_Click);
            // 
            // lblTotalVehicles
            // 
           
            // gboxActiveRentals
            // 
            this.gboxActiveRentals.Controls.Add(this.label1);
            this.gboxActiveRentals.Controls.Add(this.lblEndingToday);
            this.gboxActiveRentals.Controls.Add(this.lblActiveRentals);
            this.gboxActiveRentals.Font = new System.Drawing.Font("Sylfaen", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gboxActiveRentals.ForeColor = System.Drawing.Color.Yellow;
            this.gboxActiveRentals.Location = new System.Drawing.Point(334, 12);
            this.gboxActiveRentals.Name = "gboxActiveRentals";
            this.gboxActiveRentals.Size = new System.Drawing.Size(140, 101);
            this.gboxActiveRentals.TabIndex = 3;
            this.gboxActiveRentals.TabStop = false;
            this.gboxActiveRentals.Text = "Active Rentals";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(6, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 21);
            this.label1.TabIndex = 11;
            this.label1.Text = "00";
            // 
            // lblEndingToday
            // 
            this.lblEndingToday.AutoSize = true;
            this.lblEndingToday.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.lblEndingToday.ForeColor = System.Drawing.Color.Lime;
            this.lblEndingToday.Location = new System.Drawing.Point(6, 43);
            this.lblEndingToday.Name = "lblEndingToday";
            this.lblEndingToday.Size = new System.Drawing.Size(26, 21);
            this.lblEndingToday.TabIndex = 10;
            this.lblEndingToday.Text = "00";
            // 
            // lblActiveRentals
            // 
            this.lblActiveRentals.AutoSize = true;
            this.lblActiveRentals.Font = new System.Drawing.Font("Stencil", 14F);
            this.lblActiveRentals.ForeColor = System.Drawing.Color.Khaki;
            this.lblActiveRentals.Location = new System.Drawing.Point(6, 21);
            this.lblActiveRentals.Name = "lblActiveRentals";
            this.lblActiveRentals.Size = new System.Drawing.Size(32, 22);
            this.lblActiveRentals.TabIndex = 8;
            this.lblActiveRentals.Text = "00";
            // 
            // gboxPendingApproval
            // 
            this.gboxPendingApproval.Controls.Add(this.lblNeedsApproval);
            this.gboxPendingApproval.Controls.Add(this.lblPendingApproval);
            this.gboxPendingApproval.Font = new System.Drawing.Font("Sylfaen", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gboxPendingApproval.ForeColor = System.Drawing.Color.Yellow;
            this.gboxPendingApproval.Location = new System.Drawing.Point(670, 12);
            this.gboxPendingApproval.Name = "gboxPendingApproval";
            this.gboxPendingApproval.Size = new System.Drawing.Size(140, 101);
            this.gboxPendingApproval.TabIndex = 5;
            this.gboxPendingApproval.TabStop = false;
            this.gboxPendingApproval.Text = "Pending Approval";
            // 
            // lblNeedsApproval
            // 
            this.lblNeedsApproval.AutoSize = true;
            this.lblNeedsApproval.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.lblNeedsApproval.ForeColor = System.Drawing.Color.Crimson;
            this.lblNeedsApproval.Location = new System.Drawing.Point(6, 43);
            this.lblNeedsApproval.Name = "lblNeedsApproval";
            this.lblNeedsApproval.Size = new System.Drawing.Size(26, 21);
            this.lblNeedsApproval.TabIndex = 10;
            this.lblNeedsApproval.Text = "00";
            // 
            // lblPendingApproval
            // 
            this.lblPendingApproval.AutoSize = true;
            this.lblPendingApproval.Font = new System.Drawing.Font("Stencil", 14F);
            this.lblPendingApproval.ForeColor = System.Drawing.Color.Khaki;
            this.lblPendingApproval.Location = new System.Drawing.Point(6, 19);
            this.lblPendingApproval.Name = "lblPendingApproval";
            this.lblPendingApproval.Size = new System.Drawing.Size(32, 22);
            this.lblPendingApproval.TabIndex = 10;
            this.lblPendingApproval.Text = "00";
            // 
            // gboxTotalIncome
            // 
            this.gboxTotalIncome.Controls.Add(this.lblTotalTransactions);
            this.gboxTotalIncome.Controls.Add(this.lblTotalIncome);
            this.gboxTotalIncome.Font = new System.Drawing.Font("Sylfaen", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gboxTotalIncome.ForeColor = System.Drawing.Color.Yellow;
            this.gboxTotalIncome.Location = new System.Drawing.Point(504, 12);
            this.gboxTotalIncome.Name = "gboxTotalIncome";
            this.gboxTotalIncome.Size = new System.Drawing.Size(140, 101);
            this.gboxTotalIncome.TabIndex = 4;
            this.gboxTotalIncome.TabStop = false;
            this.gboxTotalIncome.Text = "Total Income";
            // 
            // lblTotalTransactions
            // 
            this.lblTotalTransactions.AutoSize = true;
            this.lblTotalTransactions.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalTransactions.ForeColor = System.Drawing.Color.Lime;
            this.lblTotalTransactions.Location = new System.Drawing.Point(6, 43);
            this.lblTotalTransactions.Name = "lblTotalTransactions";
            this.lblTotalTransactions.Size = new System.Drawing.Size(26, 21);
            this.lblTotalTransactions.TabIndex = 11;
            this.lblTotalTransactions.Text = "00";
            // 
            // lblTotalIncome
            // 
            this.lblTotalIncome.AutoSize = true;
            this.lblTotalIncome.Font = new System.Drawing.Font("Stencil", 14F);
            this.lblTotalIncome.ForeColor = System.Drawing.Color.Khaki;
            this.lblTotalIncome.Location = new System.Drawing.Point(6, 19);
            this.lblTotalIncome.Name = "lblTotalIncome";
            this.lblTotalIncome.Size = new System.Drawing.Size(32, 22);
            this.lblTotalIncome.TabIndex = 9;
            this.lblTotalIncome.Text = "00";
            // 
            // rentalsBindingSource
            // 
            
            // 
            // ghosting_Express_DatabaseDataSet
            // 
          
            // 
            // 
            this.AddVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.AddVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AddVehicle.ForeColor = System.Drawing.Color.Yellow;
            this.AddVehicle.Location = new System.Drawing.Point(167, 123);
            this.AddVehicle.Name = "AddVehicle";
            this.AddVehicle.Size = new System.Drawing.Size(307, 44);
            this.AddVehicle.TabIndex = 6;
            this.AddVehicle.Text = "Add Vehicle\r\n";
            this.AddVehicle.UseVisualStyleBackColor = false;
            this.AddVehicle.Click += new System.EventHandler(this.button1_Click);
            // 
            // NewRental
            // 
            this.NewRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.NewRental.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.NewRental.ForeColor = System.Drawing.Color.Yellow;
            this.NewRental.Location = new System.Drawing.Point(504, 123);
            this.NewRental.Name = "NewRental";
            this.NewRental.Size = new System.Drawing.Size(306, 44);
            this.NewRental.TabIndex = 7;
            this.NewRental.Text = "New Rental";
            this.NewRental.UseVisualStyleBackColor = false;
            this.NewRental.Click += new System.EventHandler(this.button2_Click);
            // 
            // ViewReports
            // 
            this.ViewReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.ViewReports.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ViewReports.ForeColor = System.Drawing.Color.Yellow;
            this.ViewReports.Location = new System.Drawing.Point(504, 173);
            this.ViewReports.Name = "ViewReports";
            this.ViewReports.Size = new System.Drawing.Size(306, 44);
            this.ViewReports.TabIndex = 9;
            this.ViewReports.Text = "View Reports";
            this.ViewReports.UseVisualStyleBackColor = false;
            this.ViewReports.Click += new System.EventHandler(this.button3_Click);
            // 
            // AddCustomer
            // 
            this.AddCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.AddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AddCustomer.ForeColor = System.Drawing.Color.Yellow;
            this.AddCustomer.Location = new System.Drawing.Point(167, 173);
            this.AddCustomer.Name = "AddCustomer";
            this.AddCustomer.Size = new System.Drawing.Size(307, 44);
            this.AddCustomer.TabIndex = 8;
            this.AddCustomer.Text = "Add Customer";
            this.AddCustomer.UseVisualStyleBackColor = false;
            this.AddCustomer.Click += new System.EventHandler(this.button4_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.flowLayoutPanel1);
            this.panel2.Location = new System.Drawing.Point(32, 41);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(172, 171);
            this.panel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(171, 113);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.button5);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 113);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(172, 58);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // button5
            // 
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button5.Location = new System.Drawing.Point(3, 3);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(166, 52);
            this.button5.TabIndex = 0;
            this.button5.Text = "Land Cruiser SUV\r\n$2500 per day\r\n";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel4);
            this.groupBox1.Controls.Add(this.panel3);
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Font = new System.Drawing.Font("Sitka Banner", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.Yellow;
            this.groupBox1.Location = new System.Drawing.Point(168, 223);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(642, 228);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Vehicle Overview";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.pictureBox3);
            this.panel4.Controls.Add(this.flowLayoutPanel3);
            this.panel4.Location = new System.Drawing.Point(448, 41);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(172, 171);
            this.panel4.TabIndex = 2;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.White;
            this.pictureBox3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox3.BackgroundImage")));
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(1, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(171, 113);
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.Controls.Add(this.button7);
            this.flowLayoutPanel3.Location = new System.Drawing.Point(0, 113);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(172, 58);
            this.flowLayoutPanel3.TabIndex = 0;
            // 
            // button7
            // 
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button7.Location = new System.Drawing.Point(3, 3);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(166, 52);
            this.button7.TabIndex = 2;
            this.button7.Text = "Artista Van \r\n$5000 per day\r\n";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.flowLayoutPanel2);
            this.panel3.Location = new System.Drawing.Point(238, 41);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(172, 171);
            this.panel3.TabIndex = 1;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(1, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(171, 113);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Controls.Add(this.button6);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(0, 113);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(172, 58);
            this.flowLayoutPanel2.TabIndex = 0;
            // 
            // button6
            // 
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button6.Location = new System.Drawing.Point(3, 3);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(166, 52);
            this.button6.TabIndex = 1;
            this.button6.Text = "Honda Click \r\n$1600 per day\r\n";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(13)))), ((int)(((byte)(19)))));
            this.ClientSize = new System.Drawing.Size(829, 463);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ViewReports);
            this.Controls.Add(this.AddCustomer);
            this.Controls.Add(this.NewRental);
            this.Controls.Add(this.AddVehicle);
            this.Controls.Add(this.gboxPendingApproval);
            this.Controls.Add(this.gboxActiveRentals);
            this.Controls.Add(this.gboxTotalIncome);
            this.Controls.Add(this.gboxTotalVehicles);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.Color.Red;
            this.Name = "frmDashboard";
            this.Text = "Admin Dashboard";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gboxTotalVehicles.ResumeLayout(false);
            this.gboxTotalVehicles.PerformLayout();
            this.gboxActiveRentals.ResumeLayout(false);
            this.gboxActiveRentals.PerformLayout();
            this.gboxPendingApproval.ResumeLayout(false);
            this.gboxPendingApproval.PerformLayout();
            this.gboxTotalIncome.ResumeLayout(false);
            this.gboxTotalIncome.PerformLayout();
           
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.flowLayoutPanel3.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.flowLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gboxTotalVehicles;
        private System.Windows.Forms.GroupBox gboxActiveRentals;
        private System.Windows.Forms.GroupBox gboxPendingApproval;
        private System.Windows.Forms.GroupBox gboxTotalIncome;
     
        private System.Windows.Forms.BindingSource rentalsBindingSource;
      
        private System.Windows.Forms.Label lblActiveRentals;
        private System.Windows.Forms.Label lblPendingApproval;
        private System.Windows.Forms.Label lblTotalIncome;
        private System.Windows.Forms.Label lblRented;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label lblEndingToday;
        private System.Windows.Forms.Label lblTotalTransactions;
        private System.Windows.Forms.Label lblNeedsApproval;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AddVehicle;
        private System.Windows.Forms.Button NewRental;
        private System.Windows.Forms.Button ViewReports;
        private System.Windows.Forms.Button AddCustomer;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblReports;
        private System.Windows.Forms.Label lblDrivers;
        private System.Windows.Forms.Label llblCustomers;
        private System.Windows.Forms.Label lblVehicles;
        private System.Windows.Forms.Label lblRentals;
        private System.Windows.Forms.Label lblDashboard;
    }
}

