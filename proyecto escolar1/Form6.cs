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
    public partial class Estudiantes : Form
    {
        public Estudiantes()
        {
            InitializeComponent();
            this.BackColor = Color.LightGreen; // color de fondo distinto
           
        }

        private void Estudiantes_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'proyecto_EscolarDataSet.Estudiante' Puede moverla o quitarla según sea necesario.
            this.estudianteTableAdapter.Fill(this.proyecto_EscolarDataSet.Estudiante);

        }

        private void estudianteBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.estudianteBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.proyecto_EscolarDataSet);

        }
    }
}
