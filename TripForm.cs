using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class TripForm : Form
    {
        private readonly BoletoExpressDataService _dataService = new BoletoExpressDataService();
        private readonly BindingSource _tripBindingSource = new BindingSource();
        private DataTable _routesLookup;
        private DataTable _busesLookup;
        private DataTable _conductorsLookup;

        public TripForm()
        {
            InitializeComponent();
            dataGridViewTrips.AutoGenerateColumns = true;
            dataGridViewTrips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTrips.MultiSelect = false;
            dataGridViewTrips.DataSource = _tripBindingSource;
            dataGridViewTrips.SelectionChanged += DataGridViewTrips_SelectionChanged;

            cmbEstado.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadLookups();
            LoadTrips();
        }

        private void LoadLookups()
        {
            try
            {
                _routesLookup = _dataService.GetRoutes(true);
                cmbRutaId.DataSource = _routesLookup;
                cmbRutaId.DisplayMember = "Descripcion";
                cmbRutaId.ValueMember = "RutaId";

                _busesLookup = _dataService.GetBusLookup();
                cmbBusId.DataSource = _busesLookup;
                cmbBusId.DisplayMember = "Descripcion";
                cmbBusId.ValueMember = "BusId";

                var conductors = _dataService.GetConductorLookup();
                _conductorsLookup = conductors.Clone();
                var emptyRow = _conductorsLookup.NewRow();
                emptyRow["EmpleadoId"] = DBNull.Value;
                emptyRow["NombreCompleto"] = "Sin asignar";
                _conductorsLookup.Rows.Add(emptyRow);
                foreach (DataRow row in conductors.Rows)
                {
                    _conductorsLookup.ImportRow(row);
                }

                cmbConductorId.DataSource = _conductorsLookup;
                cmbConductorId.DisplayMember = "NombreCompleto";
                cmbConductorId.ValueMember = "EmpleadoId";
                cmbConductorId.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los catálogos base.", ex);
            }
        }

        private void LoadTrips()
        {
            try
            {
                var table = _dataService.GetTripSummaries();
                _tripBindingSource.DataSource = table;
                if (table.Rows.Count > 0)
                {
                    dataGridViewTrips.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los viajes.", ex);
            }
        }

        private void btnAddTrip_Click(object sender, EventArgs e)
        {
            if (!TryGetTripInputs(out var rutaId, out var busId, out var conductorId, out var salida, out var llegada, out var estado, out var precioOverride))
            {
                return;
            }

            try
            {
                _dataService.AddTrip(rutaId, busId, conductorId, salida, llegada, estado, precioOverride);
                LoadTrips();
                ResetInputControls();
            }
            catch (Exception ex)
            {
                ShowError("Error al registrar el viaje.", ex);
            }
        }

        private void btnEditTrip_Click(object sender, EventArgs e)
        {
            var viajeId = GetSelectedTripId();
            if (viajeId == null)
            {
                MessageBox.Show("Selecciona un viaje para editar.", "Viajes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryGetTripInputs(out var rutaId, out var busId, out var conductorId, out var salida, out var llegada, out var estado, out var precioOverride))
            {
                return;
            }

            try
            {
                _dataService.UpdateTrip(viajeId.Value, rutaId, busId, conductorId, salida, llegada, estado, precioOverride);
                LoadTrips();
            }
            catch (Exception ex)
            {
                ShowError("Error al actualizar el viaje.", ex);
            }
        }

        private void btnDeleteTrip_Click(object sender, EventArgs e)
        {
            var viajeId = GetSelectedTripId();
            if (viajeId == null)
            {
                MessageBox.Show("Selecciona un viaje para eliminar.", "Viajes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar el viaje seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _dataService.DeleteTrip(viajeId.Value);
                LoadTrips();
            }
            catch (Exception ex)
            {
                ShowError("Error al eliminar el viaje.", ex);
            }
        }

        private void btnRefreshTrip_Click(object sender, EventArgs e)
        {
            LoadLookups();
            LoadTrips();
        }

        private void DataGridViewTrips_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTrips.CurrentRow?.DataBoundItem is DataRowView row)
            {
                if (int.TryParse(row["RutaId"].ToString(), out var rutaId))
                {
                    cmbRutaId.SelectedValue = rutaId;
                }

                if (int.TryParse(row["BusId"].ToString(), out var busId))
                {
                    cmbBusId.SelectedValue = busId;
                }

                if (row["ConductorId"] == DBNull.Value)
                {
                    cmbConductorId.SelectedIndex = 0;
                }
                else if (int.TryParse(row["ConductorId"].ToString(), out var conductorId))
                {
                    cmbConductorId.SelectedValue = conductorId;
                }

                if (DateTime.TryParse(row["SalidaProgramada"].ToString(), out var salida))
                {
                    dtpSalidaProgramada.Value = salida;
                }

                if (row["LlegadaEstimada"] == DBNull.Value)
                {
                    dtpLlegadaEstimada.Value = dtpSalidaProgramada.Value.AddHours(2);
                }
                else if (DateTime.TryParse(row["LlegadaEstimada"].ToString(), out var llegada))
                {
                    dtpLlegadaEstimada.Value = llegada;
                }

                var estado = row["Estado"]?.ToString();
                if (!string.IsNullOrWhiteSpace(estado))
                {
                    cmbEstado.SelectedItem = estado;
                }

                txtPrecioBaseOverride.Text = row["PrecioBaseOverride"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToDecimal(row["PrecioBaseOverride"]).ToString("0.00");
            }
        }

        private bool TryGetTripInputs(out int rutaId, out int busId, out int? conductorId, out DateTime salidaProgramada, out DateTime? llegadaEstimada, out string estado, out decimal? precioOverride)
        {
            rutaId = 0;
            busId = 0;
            conductorId = null;
            salidaProgramada = dtpSalidaProgramada.Value;
            llegadaEstimada = dtpLlegadaEstimada.Value;
            estado = cmbEstado.SelectedItem?.ToString() ?? string.Empty;
            precioOverride = null;

            if (cmbRutaId.SelectedValue == null || !int.TryParse(cmbRutaId.SelectedValue.ToString(), out rutaId))
            {
                MessageBox.Show("Selecciona una ruta válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbBusId.SelectedValue == null || !int.TryParse(cmbBusId.SelectedValue.ToString(), out busId))
            {
                MessageBox.Show("Selecciona un bus válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var conductorValue = cmbConductorId.SelectedValue;
            if (conductorValue != null && conductorValue != DBNull.Value && int.TryParse(conductorValue.ToString(), out var conductor))
            {
                conductorId = conductor;
            }

            if (dtpLlegadaEstimada.Value <= dtpSalidaProgramada.Value)
            {
                MessageBox.Show("La hora estimada de llegada debe ser posterior a la salida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(estado))
            {
                MessageBox.Show("Selecciona un estado para el viaje.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPrecioBaseOverride.Text))
            {
                if (decimal.TryParse(txtPrecioBaseOverride.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var precio) && precio >= 0)
                {
                    precioOverride = precio;
                }
                else
                {
                    MessageBox.Show("Ingresa un precio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private int? GetSelectedTripId()
        {
            if (dataGridViewTrips.CurrentRow?.DataBoundItem is DataRowView row &&
                int.TryParse(row["ViajeId"].ToString(), out var id))
            {
                return id;
            }

            return null;
        }

        private void ResetInputControls()
        {
            if (_routesLookup?.Rows.Count > 0)
            {
                cmbRutaId.SelectedIndex = 0;
            }

            if (_busesLookup?.Rows.Count > 0)
            {
                cmbBusId.SelectedIndex = 0;
            }

            cmbConductorId.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            dtpSalidaProgramada.Value = DateTime.Now.AddHours(1);
            dtpLlegadaEstimada.Value = dtpSalidaProgramada.Value.AddHours(2);
            txtPrecioBaseOverride.Clear();
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}{Environment.NewLine}{ex.Message}", "BoletoExpress", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
