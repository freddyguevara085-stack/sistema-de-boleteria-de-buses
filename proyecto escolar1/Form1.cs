using System;
using System.Windows.Forms;

namespace proyecto_escolar1
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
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

        private void btnInicio_Click(object sender, EventArgs e)
        {
            panelHijo.Controls.Clear();
            var inicio = new Inicio();
            inicio.TopLevel = false;
            inicio.FormBorderStyle = FormBorderStyle.None;
            inicio.Dock = DockStyle.Fill;
            panelHijo.Controls.Add(inicio);
            inicio.BringToFront();
            inicio.Show();
        }

        private void btnAsignatura_Click(object sender, EventArgs e)
        {
                panelHijo.Controls.Clear();
            var asignatura = new Asignatura();
            asignatura.TopLevel = false;
            asignatura.FormBorderStyle = FormBorderStyle.None;
            asignatura.Dock = DockStyle.Fill;
            panelHijo.Controls.Add(asignatura);
            asignatura.BringToFront();
            asignatura.Show();
        }

        private void btnDocente_Click(object sender, EventArgs e)
        {
            panelHijo.Controls.Clear();
            var docente = new Docente();
            docente.TopLevel = false;
            docente.FormBorderStyle = FormBorderStyle.None;
            docente.Dock = DockStyle.Fill;
            panelHijo.Controls.Add(docente);
            docente.BringToFront();
            docente.Show();
        }

        private void btnNotas_Click(object sender, EventArgs e)
        {
            panelHijo.Controls.Clear();
            var notas = new Notas();
            notas.TopLevel = false;
            notas.FormBorderStyle = FormBorderStyle.None;
            notas.Dock = DockStyle.Fill;
            panelHijo.Controls.Add(notas);
            notas.BringToFront();
            notas.Show();
        }

        private void panelHijo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnestudiante_Click(object sender, EventArgs e)
        {
         
            panelHijo.Controls.Clear();
            var estudiante = new Estudiantes();
            estudiante.TopLevel = false;
            estudiante.FormBorderStyle = FormBorderStyle.None;
            estudiante.Dock = DockStyle.Fill;
            panelHijo.Controls.Add(estudiante);
            estudiante.BringToFront();
            estudiante.Show();
        }

        private void btnperiodo_Click(object sender, EventArgs e)
        {
            panelHijo.Controls.Clear();
            var periodo = new Periodo();
            periodo.TopLevel = false;
            periodo.FormBorderStyle = FormBorderStyle.None;
            periodo.Dock = DockStyle.Fill;
            panelHijo.Controls.Add(periodo);
            periodo.BringToFront();
            periodo.Show();
        }
    }
}
