namespace WindowsFormsApp2
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managePassengersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageBusesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageRoutesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageTripsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sellTicketsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPassengers = new System.Windows.Forms.Button();
            this.btnBuses = new System.Windows.Forms.Button();
            this.btnRoutes = new System.Windows.Forms.Button();
            this.btnTrips = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.panelHijo = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.managementToolStripMenuItem,
            this.salesToolStripMenuItem,
            this.reportsToolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(847, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.fileToolStripMenuItem.Text = "&Archivo";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(96, 22);
            this.exitToolStripMenuItem.Text = "&Salir";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // managementToolStripMenuItem
            // 
            this.managementToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.managePassengersToolStripMenuItem,
            this.manageBusesToolStripMenuItem,
            this.manageRoutesToolStripMenuItem,
            this.manageTripsToolStripMenuItem});
            this.managementToolStripMenuItem.Name = "managementToolStripMenuItem";
            this.managementToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.managementToolStripMenuItem.Text = "&Gestión";
            // 
            // managePassengersToolStripMenuItem
            // 
            this.managePassengersToolStripMenuItem.Name = "managePassengersToolStripMenuItem";
            this.managePassengersToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.managePassengersToolStripMenuItem.Text = "&Gestionar Pasajeros";
            this.managePassengersToolStripMenuItem.Click += new System.EventHandler(this.managePassengersToolStripMenuItem_Click);
            // 
            // manageBusesToolStripMenuItem
            // 
            this.manageBusesToolStripMenuItem.Name = "manageBusesToolStripMenuItem";
            this.manageBusesToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.manageBusesToolStripMenuItem.Text = "&Gestionar Buses";
            this.manageBusesToolStripMenuItem.Click += new System.EventHandler(this.manageBusesToolStripMenuItem_Click);
            // 
            // manageRoutesToolStripMenuItem
            // 
            this.manageRoutesToolStripMenuItem.Name = "manageRoutesToolStripMenuItem";
            this.manageRoutesToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.manageRoutesToolStripMenuItem.Text = "&Gestionar Rutas";
            this.manageRoutesToolStripMenuItem.Click += new System.EventHandler(this.manageRoutesToolStripMenuItem_Click);
            // 
            // manageTripsToolStripMenuItem
            // 
            this.manageTripsToolStripMenuItem.Name = "manageTripsToolStripMenuItem";
            this.manageTripsToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.manageTripsToolStripMenuItem.Text = "&Gestionar Viajes";
            this.manageTripsToolStripMenuItem.Click += new System.EventHandler(this.manageTripsToolStripMenuItem_Click);
            // 
            // salesToolStripMenuItem
            // 
            this.salesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sellTicketsToolStripMenuItem});
            this.salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            this.salesToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.salesToolStripMenuItem.Text = "&Ventas";
            // 
            // sellTicketsToolStripMenuItem
            // 
            this.sellTicketsToolStripMenuItem.Name = "sellTicketsToolStripMenuItem";
            this.sellTicketsToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.sellTicketsToolStripMenuItem.Text = "&Vender Boletos";
            this.sellTicketsToolStripMenuItem.Click += new System.EventHandler(this.sellTicketsToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem1
            // 
            this.reportsToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reportsToolStripMenuItem});
            this.reportsToolStripMenuItem1.Name = "reportsToolStripMenuItem1";
            this.reportsToolStripMenuItem1.Size = new System.Drawing.Size(65, 20);
            this.reportsToolStripMenuItem1.Text = "&Reportes";
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.reportsToolStripMenuItem.Text = "&Ver Reportes";
            this.reportsToolStripMenuItem.Click += new System.EventHandler(this.reportsToolStripMenuItem_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.flowLayoutPanel1.Controls.Add(this.btnPassengers);
            this.flowLayoutPanel1.Controls.Add(this.btnBuses);
            this.flowLayoutPanel1.Controls.Add(this.btnRoutes);
            this.flowLayoutPanel1.Controls.Add(this.btnTrips);
            this.flowLayoutPanel1.Controls.Add(this.btnSales);
            this.flowLayoutPanel1.Controls.Add(this.btnReports);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 24);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 421);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // btnPassengers
            // 
            this.btnPassengers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.btnPassengers.FlatAppearance.BorderSize = 0;
            this.btnPassengers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPassengers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnPassengers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPassengers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPassengers.ForeColor = System.Drawing.Color.White;
            this.btnPassengers.Location = new System.Drawing.Point(3, 3);
            this.btnPassengers.Name = "btnPassengers";
            this.btnPassengers.Size = new System.Drawing.Size(194, 50);
            this.btnPassengers.TabIndex = 0;
            this.btnPassengers.Text = "Gestionar Pasajeros";
            this.btnPassengers.UseVisualStyleBackColor = false;
            this.btnPassengers.Click += new System.EventHandler(this.btnPassengers_Click);
            // 
            // btnBuses
            // 
            this.btnBuses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.btnBuses.FlatAppearance.BorderSize = 0;
            this.btnBuses.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnBuses.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnBuses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuses.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuses.ForeColor = System.Drawing.Color.White;
            this.btnBuses.Location = new System.Drawing.Point(3, 59);
            this.btnBuses.Name = "btnBuses";
            this.btnBuses.Size = new System.Drawing.Size(194, 50);
            this.btnBuses.TabIndex = 1;
            this.btnBuses.Text = "Gestionar Buses";
            this.btnBuses.UseVisualStyleBackColor = false;
            this.btnBuses.Click += new System.EventHandler(this.btnBuses_Click);
            // 
            // btnRoutes
            // 
            this.btnRoutes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.btnRoutes.FlatAppearance.BorderSize = 0;
            this.btnRoutes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnRoutes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnRoutes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoutes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoutes.ForeColor = System.Drawing.Color.White;
            this.btnRoutes.Location = new System.Drawing.Point(3, 115);
            this.btnRoutes.Name = "btnRoutes";
            this.btnRoutes.Size = new System.Drawing.Size(194, 50);
            this.btnRoutes.TabIndex = 2;
            this.btnRoutes.Text = "Gestionar Rutas";
            this.btnRoutes.UseVisualStyleBackColor = false;
            this.btnRoutes.Click += new System.EventHandler(this.btnRoutes_Click);
            // 
            // btnTrips
            // 
            this.btnTrips.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.btnTrips.FlatAppearance.BorderSize = 0;
            this.btnTrips.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnTrips.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnTrips.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrips.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrips.ForeColor = System.Drawing.Color.White;
            this.btnTrips.Location = new System.Drawing.Point(3, 171);
            this.btnTrips.Name = "btnTrips";
            this.btnTrips.Size = new System.Drawing.Size(194, 50);
            this.btnTrips.TabIndex = 3;
            this.btnTrips.Text = "Gestionar Viajes";
            this.btnTrips.UseVisualStyleBackColor = false;
            this.btnTrips.Click += new System.EventHandler(this.btnTrips_Click);
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSales.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSales.ForeColor = System.Drawing.Color.White;
            this.btnSales.Location = new System.Drawing.Point(3, 227);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(194, 50);
            this.btnSales.TabIndex = 4;
            this.btnSales.Text = "Vender Boletos";
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(201)))), ((int)(((byte)(163)))));
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(3, 283);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(194, 50);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "Ver Reportes";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // panelHijo
            // 
            this.panelHijo.BackColor = System.Drawing.Color.White;
            this.panelHijo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHijo.Location = new System.Drawing.Point(200, 24);
            this.panelHijo.Name = "panelHijo";
            this.panelHijo.Size = new System.Drawing.Size(647, 421);
            this.panelHijo.TabIndex = 5;
            this.panelHijo.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHijo_Paint);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(847, 445);
            this.Controls.Add(this.panelHijo);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Panel Principal - BoletoExpress";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem managementToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem managePassengersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageBusesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageRoutesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageTripsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sellTicketsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnPassengers;
        private System.Windows.Forms.Button btnBuses;
        private System.Windows.Forms.Button btnRoutes;
        private System.Windows.Forms.Button btnTrips;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel panelHijo;
    }
}
