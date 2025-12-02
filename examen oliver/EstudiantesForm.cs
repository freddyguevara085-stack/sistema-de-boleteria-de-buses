using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExamenOliver
{
    public partial class EstudiantesForm : Form
    {
        private int selectedEstudianteId = -1;

        public EstudiantesForm()
        {
            InitializeComponent();
            LoadEstudiantes();
        }

        private void LoadEstudiantes()
        {
            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT EstudianteId, Nombre, Apellido, DNI, Correo, FechaNacimiento, Activo FROM Estudiantes WHERE Activo = 1";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvEstudiantes.DataSource = dt;
                    dgvEstudiantes.Columns["EstudianteId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar estudiantes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvEstudiantes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEstudiantes.SelectedRows.Count > 0)
            {
                var row = dgvEstudiantes.SelectedRows[0];
                selectedEstudianteId = Convert.ToInt32(row.Cells["EstudianteId"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtApellido.Text = row.Cells["Apellido"].Value.ToString();
                txtDNI.Text = row.Cells["DNI"].Value?.ToString() ?? "";
                txtCorreo.Text = row.Cells["Correo"].Value?.ToString() ?? "";
                if (row.Cells["FechaNacimiento"].Value != DBNull.Value)
                    dtpFechaNacimiento.Value = Convert.ToDateTime(row.Cells["FechaNacimiento"].Value);
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Nombre y Apellido son obligatorios", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Estudiantes (Nombre, Apellido, DNI, Correo, FechaNacimiento, Activo) VALUES (@Nombre, @Apellido, @DNI, @Correo, @Fecha, 1)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@DNI", string.IsNullOrWhiteSpace(txtDNI.Text) ? (object)DBNull.Value : txtDNI.Text);
                    cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text);
                    cmd.Parameters.AddWithValue("@Fecha", dtpFechaNacimiento.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Estudiante agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEstudiantes();
                    BtnLimpiar_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar estudiante: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (selectedEstudianteId == -1)
            {
                MessageBox.Show("Seleccione un estudiante", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Estudiantes SET Nombre=@Nombre, Apellido=@Apellido, DNI=@DNI, Correo=@Correo, FechaNacimiento=@Fecha WHERE EstudianteId=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", selectedEstudianteId);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@DNI", string.IsNullOrWhiteSpace(txtDNI.Text) ? (object)DBNull.Value : txtDNI.Text);
                    cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text);
                    cmd.Parameters.AddWithValue("@Fecha", dtpFechaNacimiento.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Estudiante actualizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEstudiantes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar estudiante: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (selectedEstudianteId == -1)
            {
                MessageBox.Show("Seleccione un estudiante", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("¿Está seguro de eliminar este estudiante?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DataService.GetConnection())
                    {
                        conn.Open();
                        string query = "UPDATE Estudiantes SET Activo=0 WHERE EstudianteId=@Id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Id", selectedEstudianteId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Estudiante eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEstudiantes();
                        BtnLimpiar_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar estudiante: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();
            txtCorreo.Clear();
            dtpFechaNacimiento.Value = DateTime.Now;
            selectedEstudianteId = -1;
            dgvEstudiantes.ClearSelection();
        }
    }
}
