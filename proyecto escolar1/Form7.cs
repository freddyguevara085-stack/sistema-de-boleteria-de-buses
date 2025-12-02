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
    public partial class Periodo : Form
    {
        public Periodo()
        {
            InitializeComponent();
            this.BackColor = Color.LightGreen; // color de fondo distinto
         
        }

        private void Periodo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'proyecto_EscolarDataSet.Imparticion' Puede moverla o quitarla según sea necesario.
            this.imparticionTableAdapter.Fill(this.proyecto_EscolarDataSet.Imparticion);

        }

        private void imparticionBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.imparticionBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.proyecto_EscolarDataSet);

        }
    }
}
