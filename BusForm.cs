using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class BusForm : Form
    {
        private readonly BoletoExpressDataService _dataService = new BoletoExpressDataService();
        private readonly BindingSource _busBindingSource = new BindingSource();
        private readonly BindingSource _seatBindingSource = new BindingSource();

        public BusForm()
        {
            InitializeComponent();
            dataGridViewBuses.AutoGenerateColumns = true;
            dataGridViewBuses.MultiSelect = false;
            dataGridViewBuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBuses.DataSource = _busBindingSource;
            dataGridViewBuses.SelectionChanged += DataGridViewBuses_SelectionChanged;

            dataGridViewSeats.AutoGenerateColumns = true;
            dataGridViewSeats.MultiSelect = false;
            dataGridViewSeats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSeats.DataSource = _seatBindingSource;

            if (cmbEstado.Items.Count > 0)
            {
                cmbEstado.SelectedIndex = 0;
            }

            if (cmbTipo.Items.Count > 0)
            {
                cmbTipo.SelectedIndex = 0;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadBuses();
        }

        private void LoadBuses()
        {
            try
            {
                var table = _dataService.GetBuses();
                _busBindingSource.DataSource = table;
                if (table.Rows.Count > 0)
                {
                    dataGridViewBuses.Rows[0].Selected = true;
                }
                else
                {
                    _seatBindingSource.DataSource = null;
                    ClearBusInputs();
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los buses.", ex);
            }
        }

        private void LoadSeats(int busId)
        {
            try
            {
                _seatBindingSource.DataSource = _dataService.GetSeatsByBus(busId);
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los asientos.", ex);
            }
        }

        private void btnAddBus_Click(object sender, EventArgs e)
        {
            if (!TryGetBusInputs(out var placa, out var numeroUnidad, out var capacidad, out var estado))
            {
                return;
            }

            try
            {
                _dataService.AddBus(placa, numeroUnidad, capacidad, estado);
                LoadBuses();
                ClearBusInputs();
            }
            catch (Exception ex)
            {
                ShowError("Error al registrar el bus.", ex);
            }
        }

        private void btnEditBus_Click(object sender, EventArgs e)
        {
            var busId = GetSelectedBusId();
            if (busId == null)
            {
                MessageBox.Show("Selecciona un bus para editar.", "Buses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryGetBusInputs(out var placa, out var numeroUnidad, out var capacidad, out var estado))
            {
                return;
            }

            try
            {
                _dataService.UpdateBus(busId.Value, placa, numeroUnidad, capacidad, estado);
                LoadBuses();
            }
            catch (Exception ex)
            {
                ShowError("Error al actualizar el bus.", ex);
            }
        }

        private void btnDeleteBus_Click(object sender, EventArgs e)
        {
            var busId = GetSelectedBusId();
            if (busId == null)
            {
                MessageBox.Show("Selecciona un bus para eliminar.", "Buses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar el bus seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _dataService.DeleteBus(busId.Value);
                LoadBuses();
            }
            catch (Exception ex)
            {
                ShowError("Error al eliminar el bus.", ex);
            }
        }

        private void btnRefreshBus_Click(object sender, EventArgs e)
        {
            LoadBuses();
        }

        private void btnAddSeat_Click(object sender, EventArgs e)
        {
            var busId = GetSelectedBusId();
            if (busId == null)
            {
                MessageBox.Show("Selecciona un bus para asignar asientos.", "Asientos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtAsientoNumero.Text, out var seatNumber) || seatNumber <= 0)
            {
                MessageBox.Show("Ingresa un número de asiento válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el tipo de asiento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _dataService.AddSeat(busId.Value, seatNumber, cmbTipo.SelectedItem.ToString());
                LoadSeats(busId.Value);
                ClearSeatInputs();
            }
            catch (Exception ex)
            {
                ShowError("Error al registrar el asiento.", ex);
            }
        }

        private void btnDeleteSeat_Click(object sender, EventArgs e)
        {
            var busId = GetSelectedBusId();
            var seatNumber = GetSelectedSeatNumber();
            if (busId == null || seatNumber == null)
            {
                MessageBox.Show("Selecciona un asiento para eliminar.", "Asientos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar el asiento seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _dataService.DeleteSeat(busId.Value, seatNumber.Value);
                LoadSeats(busId.Value);
            }
            catch (Exception ex)
            {
                ShowError("Error al eliminar el asiento.", ex);
            }
        }

        private void DataGridViewBuses_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBuses.CurrentRow?.DataBoundItem is DataRowView row)
            {
                txtPlaca.Text = row["Placa"]?.ToString();
                txtNumeroUnidad.Text = row["NumeroUnidad"]?.ToString();
                txtCapacidad.Text = row["Capacidad"]?.ToString();
                var estado = row["Estado"]?.ToString();
                if (!string.IsNullOrEmpty(estado))
                {
                    cmbEstado.SelectedItem = estado;
                }

                if (int.TryParse(row["BusId"].ToString(), out var busId))
                {
                    LoadSeats(busId);
                }
            }
        }

        private bool TryGetBusInputs(out string placa, out string numeroUnidad, out int capacidad, out string estado)
        {
            placa = txtPlaca.Text?.Trim() ?? string.Empty;
            numeroUnidad = txtNumeroUnidad.Text?.Trim() ?? string.Empty;
            estado = cmbEstado.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(placa) || string.IsNullOrWhiteSpace(numeroUnidad) || string.IsNullOrWhiteSpace(estado))
            {
                MessageBox.Show("Placa, Número de unidad y Estado son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                capacidad = 0;
                return false;
            }

            if (!int.TryParse(txtCapacidad.Text, out capacidad) || capacidad <= 0)
            {
                MessageBox.Show("Ingresa una capacidad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private int? GetSelectedBusId()
        {
            if (dataGridViewBuses.CurrentRow?.DataBoundItem is DataRowView row &&
                int.TryParse(row["BusId"].ToString(), out var id))
            {
                return id;
            }

            return null;
        }

        private int? GetSelectedSeatNumber()
        {
            if (dataGridViewSeats.CurrentRow?.DataBoundItem is DataRowView row &&
                int.TryParse(row["AsientoNumero"].ToString(), out var seatNumber))
            {
                return seatNumber;
            }

            return null;
        }

        private void ClearBusInputs()
        {
            txtPlaca.Clear();
            txtNumeroUnidad.Clear();
            txtCapacidad.Clear();
            if (cmbEstado.Items.Count > 0)
            {
                cmbEstado.SelectedIndex = 0;
            }
        }

        private void ClearSeatInputs()
        {
            txtAsientoNumero.Clear();
            if (cmbTipo.Items.Count > 0)
            {
                cmbTipo.SelectedIndex = 0;
            }
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}{Environment.NewLine}{ex.Message}", "BoletoExpress", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
