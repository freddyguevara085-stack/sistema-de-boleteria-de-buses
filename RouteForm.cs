using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class RouteForm : Form
    {
        private readonly BoletoExpressDataService _dataService = new BoletoExpressDataService();
        private readonly BindingSource _routeBindingSource = new BindingSource();
        private bool _selectedRouteActivo = true;

        public RouteForm()
        {
            InitializeComponent();
            dataGridViewRoutes.AutoGenerateColumns = true;
            dataGridViewRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRoutes.MultiSelect = false;
            dataGridViewRoutes.DataSource = _routeBindingSource;
            dataGridViewRoutes.SelectionChanged += DataGridViewRoutes_SelectionChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadRoutes();
        }

        private void LoadRoutes()
        {
            try
            {
                var table = _dataService.GetRoutes();
                _routeBindingSource.DataSource = table;
                if (table.Rows.Count > 0)
                {
                    dataGridViewRoutes.Rows[0].Selected = true;
                }
                else
                {
                    ClearInputs();
                    _selectedRouteActivo = true;
                }
            }
            catch (Exception ex)
            {
                ShowError("No se pudieron cargar las rutas.", ex);
            }
        }

        private void btnAddRoute_Click(object sender, EventArgs e)
        {
            if (!TryGetRouteInputs(out var origen, out var destino, out var precioBase, out var distanciaKm, out var duracionMin))
            {
                return;
            }

            try
            {
                _dataService.AddRoute(origen, destino, distanciaKm, duracionMin, precioBase, true);
                LoadRoutes();
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError("Error al registrar la ruta.", ex);
            }
        }

        private void btnEditRoute_Click(object sender, EventArgs e)
        {
            var rutaId = GetSelectedRouteId();
            if (rutaId == null)
            {
                MessageBox.Show("Selecciona una ruta para editar.", "Rutas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryGetRouteInputs(out var origen, out var destino, out var precioBase, out var distanciaKm, out var duracionMin))
            {
                return;
            }

            try
            {
                _dataService.UpdateRoute(rutaId.Value, origen, destino, distanciaKm, duracionMin, precioBase, _selectedRouteActivo);
                LoadRoutes();
            }
            catch (Exception ex)
            {
                ShowError("Error al actualizar la ruta.", ex);
            }
        }

        private void btnDeleteRoute_Click(object sender, EventArgs e)
        {
            var rutaId = GetSelectedRouteId();
            if (rutaId == null)
            {
                MessageBox.Show("Selecciona una ruta para eliminar.", "Rutas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar la ruta seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _dataService.DeleteRoute(rutaId.Value);
                LoadRoutes();
            }
            catch (Exception ex)
            {
                ShowError("Error al eliminar la ruta.", ex);
            }
        }

        private void btnRefreshRoute_Click(object sender, EventArgs e)
        {
            LoadRoutes();
        }

        private void DataGridViewRoutes_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRoutes.CurrentRow?.DataBoundItem is DataRowView row)
            {
                txtOrigen.Text = row["Origen"]?.ToString();
                txtDestino.Text = row["Destino"]?.ToString();
                txtDistanciaKm.Text = row["DistanciaKm"] == DBNull.Value ? string.Empty : row["DistanciaKm"].ToString();
                txtDuracionMin.Text = row["DuracionMin"] == DBNull.Value ? string.Empty : row["DuracionMin"].ToString();
                txtPrecioBase.Text = row["PrecioBase"]?.ToString();
                _selectedRouteActivo = row["Activo"] != DBNull.Value && (bool)row["Activo"];
            }
        }

        private bool TryGetRouteInputs(out string origen, out string destino, out decimal precioBase, out decimal? distanciaKm, out int? duracionMin)
        {
            origen = txtOrigen.Text?.Trim() ?? string.Empty;
            destino = txtDestino.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(origen) || string.IsNullOrWhiteSpace(destino))
            {
                MessageBox.Show("Origen y Destino son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                precioBase = 0;
                distanciaKm = null;
                duracionMin = null;
                return false;
            }

            if (!decimal.TryParse(txtPrecioBase.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out precioBase) || precioBase <= 0)
            {
                MessageBox.Show("Ingresa un precio base válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                distanciaKm = null;
                duracionMin = null;
                return false;
            }

            distanciaKm = null;
            if (!string.IsNullOrWhiteSpace(txtDistanciaKm.Text))
            {
                if (decimal.TryParse(txtDistanciaKm.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var distancia) && distancia >= 0)
                {
                    distanciaKm = distancia;
                }
                else
                {
                    MessageBox.Show("Ingresa una distancia válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    duracionMin = null;
                    return false;
                }
            }

            duracionMin = null;
            if (!string.IsNullOrWhiteSpace(txtDuracionMin.Text))
            {
                if (int.TryParse(txtDuracionMin.Text, out var duracion) && duracion >= 0)
                {
                    duracionMin = duracion;
                }
                else
                {
                    MessageBox.Show("Ingresa una duración válida (en minutos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private int? GetSelectedRouteId()
        {
            if (dataGridViewRoutes.CurrentRow?.DataBoundItem is DataRowView row &&
                int.TryParse(row["RutaId"].ToString(), out var id))
            {
                return id;
            }

            return null;
        }

        private void ClearInputs()
        {
            txtOrigen.Clear();
            txtDestino.Clear();
            txtDistanciaKm.Clear();
            txtDuracionMin.Clear();
            txtPrecioBase.Clear();
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}{Environment.NewLine}{ex.Message}", "BoletoExpress", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
