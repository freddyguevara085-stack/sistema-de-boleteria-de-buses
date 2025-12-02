using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class PassengerForm : Form
    {
        private readonly BoletoExpressDataService _dataService = new BoletoExpressDataService();
        private readonly BindingSource _passengerBindingSource = new BindingSource();

        public PassengerForm()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = _passengerBindingSource;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadPassengers();
        }

        private void LoadPassengers()
        {
            try
            {
                var table = _dataService.GetPassengers();
                _passengerBindingSource.DataSource = table;
                if (table.Rows.Count > 0)
                {
                    dataGridView1.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los pasajeros.", ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidatePassengerInputs(out var nombres, out var apellidos))
            {
                return;
            }

            try
            {
                _dataService.AddPassenger(nombres, apellidos, txtDNI.Text, txtTelefono.Text, txtCorreo.Text);
                LoadPassengers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError("Error al registrar el pasajero.", ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var pasajeroId = GetSelectedPassengerId();
            if (pasajeroId == null)
            {
                MessageBox.Show("Selecciona un pasajero para editar.", "Pasajeros", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidatePassengerInputs(out var nombres, out var apellidos))
            {
                return;
            }

            try
            {
                _dataService.UpdatePassenger(pasajeroId.Value, nombres, apellidos, txtDNI.Text, txtTelefono.Text, txtCorreo.Text);
                LoadPassengers();
            }
            catch (Exception ex)
            {
                ShowError("Error al actualizar el pasajero.", ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var pasajeroId = GetSelectedPassengerId();
            if (pasajeroId == null)
            {
                MessageBox.Show("Selecciona un pasajero para eliminar.", "Pasajeros", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar al pasajero seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _dataService.DeletePassenger(pasajeroId.Value);
                LoadPassengers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError("Error al eliminar el pasajero.", ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPassengers();
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is DataRowView row)
            {
                txtNombres.Text = row["Nombres"]?.ToString();
                txtApellidos.Text = row["Apellidos"]?.ToString();
                txtDNI.Text = row["DNI"] == DBNull.Value ? string.Empty : row["DNI"].ToString();
                txtTelefono.Text = row["Telefono"] == DBNull.Value ? string.Empty : row["Telefono"].ToString();
                txtCorreo.Text = row["Correo"] == DBNull.Value ? string.Empty : row["Correo"].ToString();
            }
        }

        private void ClearInputs()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtDNI.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
        }

        private bool ValidatePassengerInputs(out string nombres, out string apellidos)
        {
            nombres = txtNombres.Text?.Trim() ?? string.Empty;
            apellidos = txtApellidos.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
            {
                MessageBox.Show("Nombres y Apellidos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private int? GetSelectedPassengerId()
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is DataRowView row &&
                int.TryParse(row["PasajeroId"].ToString(), out var id))
            {
                return id;
            }

            return null;
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}{Environment.NewLine}{ex.Message}", "BoletoExpress", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
