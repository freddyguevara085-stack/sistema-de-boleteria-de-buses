using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Método reutilizable para mostrar un formulario dentro del panel principal
        private void MostrarEnPanel(Form child)
        {
            panelHijo.Controls.Clear();

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            panelHijo.Controls.Add(child);
            child.BringToFront();
            child.Show();
        }

        private void managePassengersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var passengerForm = new PassengerForm();
            MostrarEnPanel(passengerForm);
        }

        private void manageBusesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var busForm = new BusForm();
            MostrarEnPanel(busForm);
        }

        private void manageRoutesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var routeForm = new RouteForm();
            MostrarEnPanel(routeForm);
        }

        private void manageTripsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var tripForm = new TripForm();
            MostrarEnPanel(tripForm);
        }

        private void sellTicketsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ticketSaleForm = new TicketSaleForm();
            MostrarEnPanel(ticketSaleForm);
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var reportForm = new ReportForm();
            MostrarEnPanel(reportForm);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPassengers_Click(object sender, EventArgs e)
        {
            managePassengersToolStripMenuItem_Click(sender, e);
        }

        private void btnBuses_Click(object sender, EventArgs e)
        {
            manageBusesToolStripMenuItem_Click(sender, e);
        }

        private void btnRoutes_Click(object sender, EventArgs e)
        {
            manageRoutesToolStripMenuItem_Click(sender, e);
        }

        private void btnTrips_Click(object sender, EventArgs e)
        {
            manageTripsToolStripMenuItem_Click(sender, e);
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            sellTicketsToolStripMenuItem_Click(sender, e);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            reportsToolStripMenuItem_Click(sender, e);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (panelHijo.Controls.Count == 0)
            {
                var lblWelcome = new Label
                {
                    Text = "Bienvenido - Seleccione una opción",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                    ForeColor = Color.DimGray
                };
                panelHijo.Controls.Add(lblWelcome);
            }   
        }

        private void panelHijo_Paint(object sender, PaintEventArgs e)
        {
            if (panelHijo.Controls.Count == 0)
            {
                var lbl = new Label
                {
                    Text = "Bienvenido - Seleccione una opción",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                    ForeColor = Color.DimGray
                };
                panelHijo.Controls.Add(lbl);
            }
        }
    }
}
