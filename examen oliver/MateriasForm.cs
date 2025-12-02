using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExamenOliver
{
    public partial class MateriasForm : Form
    {
        private int selectedMateriaId = -1;

        public MateriasForm()
        {
            InitializeComponent();
            LoadMaterias();
        }

        private void LoadMaterias()
        {
            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT MateriaId, NombreMateria, Creditos, Profesor, Activo FROM Materias WHERE Activo = 1";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMaterias.DataSource = dt;
                    dgvMaterias.Columns["MateriaId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar materias: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMaterias_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMaterias.SelectedRows.Count > 0)
            {
                var row = dgvMaterias.SelectedRows[0];
                selectedMateriaId = Convert.ToInt32(row.Cells["MateriaId"].Value);
                txtNombreMateria.Text = row.Cells["NombreMateria"].Value.ToString();
                txtCreditos.Text = row.Cells["Creditos"].Value.ToString();
                txtProfesor.Text = row.Cells["Profesor"].Value?.ToString() ?? "";
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreMateria.Text) || string.IsNullOrWhiteSpace(txtCreditos.Text))
            {
                MessageBox.Show("Nombre de Materia y Créditos son obligatorios", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCreditos.Text, out int creditos))
            {
                MessageBox.Show("Créditos debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Materias (NombreMateria, Creditos, Profesor, Activo) VALUES (@Nombre, @Creditos, @Profesor, 1)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombreMateria.Text);
                    cmd.Parameters.AddWithValue("@Creditos", creditos);
                    cmd.Parameters.AddWithValue("@Profesor", string.IsNullOrWhiteSpace(txtProfesor.Text) ? (object)DBNull.Value : txtProfesor.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Materia agregada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMaterias();
                    BtnLimpiar_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar materia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (selectedMateriaId == -1)
            {
                MessageBox.Show("Seleccione una materia", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCreditos.Text, out int creditos))
            {
                MessageBox.Show("Créditos debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Materias SET NombreMateria=@Nombre, Creditos=@Creditos, Profesor=@Profesor WHERE MateriaId=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", selectedMateriaId);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombreMateria.Text);
                    cmd.Parameters.AddWithValue("@Creditos", creditos);
                    cmd.Parameters.AddWithValue("@Profesor", string.IsNullOrWhiteSpace(txtProfesor.Text) ? (object)DBNull.Value : txtProfesor.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Materia actualizada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMaterias();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar materia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (selectedMateriaId == -1)
            {
                MessageBox.Show("Seleccione una materia", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("¿Está seguro de eliminar esta materia?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DataService.GetConnection())
                    {
                        conn.Open();
                        string query = "UPDATE Materias SET Activo=0 WHERE MateriaId=@Id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Id", selectedMateriaId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Materia eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaterias();
                        BtnLimpiar_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar materia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombreMateria.Clear();
            txtCreditos.Clear();
            txtProfesor.Clear();
            selectedMateriaId = -1;
            dgvMaterias.ClearSelection();
        }
    }
}
