using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class TicketSaleForm : Form
    {
        private readonly BoletoExpressDataService _dataService = new BoletoExpressDataService();
        private readonly BindingSource _tripBindingSource = new BindingSource();
        private int? _selectedTripId;
        private decimal _basePrice;

        public TicketSaleForm()
        {
            InitializeComponent();
            dataGridViewTrips.AutoGenerateColumns = true;
            dataGridViewTrips.MultiSelect = false;
            dataGridViewTrips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTrips.DataSource = _tripBindingSource;
            dataGridViewTrips.SelectionChanged += DataGridViewTrips_SelectionChanged;

            if (cmbPaymentMethod.Items.Count > 0)
            {
                cmbPaymentMethod.SelectedIndex = 0;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadOriginsAndDestinations();
            LoadPassengers();
            SearchTrips();
        }

        private void LoadOriginsAndDestinations()
        {
            try
            {
                var routes = _dataService.GetRoutes(true);
                var origins = routes.DefaultView.ToTable(true, "Origen");
                var destinations = routes.DefaultView.ToTable(true, "Destino");

                cmbOrigen.Items.Clear();
                cmbDestino.Items.Clear();

                cmbOrigen.Items.Add("(Todos)");
                foreach (DataRow row in origins.Rows)
                {
                    cmbOrigen.Items.Add(row["Origen"].ToString());
                }

                cmbDestino.Items.Add("(Todos)");
                foreach (DataRow row in destinations.Rows)
                {
                    cmbDestino.Items.Add(row["Destino"].ToString());
                }

                if (cmbOrigen.Items.Count > 0)
                {
                    cmbOrigen.SelectedIndex = 0;
                }

                if (cmbDestino.Items.Count > 0)
                {
                    cmbDestino.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar las rutas para búsqueda.", ex);
            }
        }

        private void LoadPassengers()
        {
            try
            {
                var passengers = _dataService.GetPassengerLookup();
                cmbPassenger.DataSource = passengers;
                cmbPassenger.DisplayMember = "NombreCompleto";
                cmbPassenger.ValueMember = "PasajeroId";
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los pasajeros.", ex);
            }
        }

        private void SearchTrips()
        {
            try
            {
                var selectedOrigin = GetComboValue(cmbOrigen);
                var selectedDestination = GetComboValue(cmbDestino);
                var trips = _dataService.SearchTrips(dtpFecha.Value.Date, selectedOrigin, selectedDestination);
                _tripBindingSource.DataSource = trips;
                if (trips.Rows.Count > 0)
                {
                    dataGridViewTrips.Rows[0].Selected = true;
                }
                else
                {
                    ClearTripSelection();
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron buscar los viajes.", ex);
            }
        }

        private static string GetComboValue(ComboBox comboBox)
        {
            if (comboBox.SelectedIndex <= 0)
            {
                return null;
            }

            return comboBox.SelectedItem?.ToString();
        }

        private void btnSearchTrips_Click(object sender, EventArgs e)
        {
            SearchTrips();
        }

        private void DataGridViewTrips_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTrips.CurrentRow?.DataBoundItem is DataRowView row)
            {
                _selectedTripId = Convert.ToInt32(row["ViajeId"]);
                _basePrice = Convert.ToDecimal(row["Precio"]);
                txtTotal.Text = _basePrice.ToString("0.00");
                LoadSeatOptions();
            }
        }

        private void LoadSeatOptions()
        {
            cmbSeat.DataSource = null;
            if (_selectedTripId == null)
            {
                return;
            }

            try
            {
                var seats = _dataService.GetAvailableSeatsForTrip(_selectedTripId.Value);
                var available = seats.Clone();
                available.Columns.Add("Display", typeof(string));
                foreach (DataRow seat in seats.Rows)
                {
                    if (seat["Disponible"] != DBNull.Value && Convert.ToInt32(seat["Disponible"]) == 1)
                    {
                        var newRow = available.NewRow();
                        newRow["BusId"] = seat["BusId"];
                        newRow["AsientoNumero"] = seat["AsientoNumero"];
                        newRow["Tipo"] = seat["Tipo"];
                        newRow["Display"] = $"{seat["AsientoNumero"]} - {seat["Tipo"]}";
                        available.Rows.Add(newRow);
                    }
                }

                cmbSeat.DataSource = available;
                cmbSeat.DisplayMember = "Display";
                cmbSeat.ValueMember = "AsientoNumero";
                if (available.Rows.Count > 0)
                {
                    cmbSeat.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar los asientos disponibles.", ex);
            }
        }

        private void btnSelectSeat_Click(object sender, EventArgs e)
        {
            LoadSeatOptions();
        }

        private void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            var finalPrice = CalculateTotalPrice();
            txtTotal.Text = finalPrice.ToString("0.00");
        }

        private decimal CalculateTotalPrice()
        {
            if (_basePrice <= 0)
            {
                return 0;
            }

            decimal price = _basePrice;
            if (cmbSeat.SelectedItem is DataRowView seatRow)
            {
                var tipo = seatRow["Tipo"]?.ToString();
                if (!string.IsNullOrWhiteSpace(tipo) && tipo.Equals("Preferencial", StringComparison.OrdinalIgnoreCase))
                {
                    price = Math.Round(price * 1.1m, 2);
                }
            }

            return price;
        }

        private void btnSellTicket_Click(object sender, EventArgs e)
        {
            if (_selectedTripId == null)
            {
                MessageBox.Show("Selecciona un viaje.", "Venta de boletos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbPassenger.SelectedValue == null || !int.TryParse(cmbPassenger.SelectedValue.ToString(), out var pasajeroId))
            {
                MessageBox.Show("Selecciona un pasajero válido.", "Venta de boletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSeat.SelectedValue == null || !int.TryParse(cmbSeat.SelectedValue.ToString(), out var asiento))
            {
                MessageBox.Show("Selecciona un asiento disponible.", "Venta de boletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPaymentMethod.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un método de pago.", "Venta de boletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTotal.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var total) || total <= 0)
            {
                total = CalculateTotalPrice();
            }

            try
            {
                var qrCode = Guid.NewGuid().ToString("N");
                _dataService.SellTicket(_selectedTripId.Value, pasajeroId, asiento, total, "Emitido", qrCode, 1);
                MessageBox.Show("Boleto emitido exitosamente.", "Venta de boletos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSeatOptions();
            }
            catch (Exception ex)
            {
                ShowError("No se pudo completar la venta.", ex);
            }
        }

        private void ClearTripSelection()
        {
            _selectedTripId = null;
            _basePrice = 0;
            cmbSeat.DataSource = null;
            txtTotal.Clear();
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}{Environment.NewLine}{ex.Message}", "BoletoExpress", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
