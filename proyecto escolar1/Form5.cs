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
    public partial class Notas : Form
    {
        public Notas()
        {
            InitializeComponent();
            this.BackColor = Color.LightSkyBlue;
            

        }

        private void Notas_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'proyecto_EscolarDataSet.Nota' Puede moverla o quitarla según sea necesario.
            this.notaTableAdapter.Fill(this.proyecto_EscolarDataSet.Nota);

        }

        private void notaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.notaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.proyecto_EscolarDataSet);

        }
    }
}
