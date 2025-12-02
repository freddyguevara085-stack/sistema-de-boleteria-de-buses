using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_escolar1
{
    public partial class Asignatura : Form
    {
        public Asignatura()
        {
            InitializeComponent();
            this.BackColor = Color.LightGreen; // color de fondo distinto


        }

        private void Asignatura_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'proyecto_EscolarDataSet.Asignatura' Puede moverla o quitarla según sea necesario.
            this.asignaturaTableAdapter.Fill(this.proyecto_EscolarDataSet.Asignatura);

        }

        private void asignaturaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.asignaturaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.proyecto_EscolarDataSet);

        }

        private void idAsignaturaTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
