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
    public partial class Docente : Form
    {
        public Docente()
        {
            InitializeComponent();
            this.BackColor = Color.LightCoral;
        }
      

        private void Docente_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'proyecto_EscolarDataSet.Docente' Puede moverla o quitarla según sea necesario.
            this.docenteTableAdapter.Fill(this.proyecto_EscolarDataSet.Docente);

        }

        private void docenteBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.docenteBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.proyecto_EscolarDataSet);

        }
    }
}
