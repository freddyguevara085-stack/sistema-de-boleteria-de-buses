using System;
using System.Drawing;
using System.Windows.Forms;

namespace ExamenOliver
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Show welcome message
            var lblWelcome = new Label
            {
                Text = "Bienvenido al Sistema de Registro de Estudiantes\n\nSeleccione una opción del menú lateral",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Regular),
                ForeColor = Color.Gray
            };
            panelHijo.Controls.Add(lblWelcome);
        }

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

        private void ResetButtonColors()
        {
            btnEstudiantes.BackColor = Color.FromArgb(62, 62, 66);
            btnMaterias.BackColor = Color.FromArgb(62, 62, 66);
            btnReportes.BackColor = Color.FromArgb(62, 62, 66);
        }

        private void BtnEstudiantes_Click(object sender, EventArgs e)
        {
            ResetButtonColors();
            btnEstudiantes.BackColor = Color.FromArgb(0, 122, 204);
            MostrarEnPanel(new EstudiantesForm());
        }

        private void BtnMaterias_Click(object sender, EventArgs e)
        {
            ResetButtonColors();
            btnMaterias.BackColor = Color.FromArgb(0, 122, 204);
            MostrarEnPanel(new MateriasForm());
        }

        private void BtnReportes_Click(object sender, EventArgs e)
        {
            ResetButtonColors();
            btnReportes.BackColor = Color.FromArgb(0, 122, 204);
            MostrarEnPanel(new ReportesForm());
        }
    }
}
