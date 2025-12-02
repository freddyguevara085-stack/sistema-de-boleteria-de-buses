using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExamenOliver
{
    public partial class ReportesForm : Form
    {
        public ReportesForm()
        {
            InitializeComponent();
            LoadReportes();
        }

        private void LoadReportes()
        {
            try
            {
                using (var conn = DataService.GetConnection())
                {
                    conn.Open();

                    // Total Estudiantes
                    SqlCommand cmdEstudiantes = new SqlCommand("SELECT COUNT(*) FROM Estudiantes WHERE Activo=1", conn);
                    lblTotalEstudiantes.Text = cmdEstudiantes.ExecuteScalar().ToString();

                    // Total Materias
                    SqlCommand cmdMaterias = new SqlCommand("SELECT COUNT(*) FROM Materias WHERE Activo=1", conn);
                    lblTotalMaterias.Text = cmdMaterias.ExecuteScalar().ToString();

                    // Total Inscripciones
                    SqlCommand cmdInscripciones = new SqlCommand("SELECT COUNT(*) FROM Inscripciones", conn);
                    lblTotalInscripciones.Text = cmdInscripciones.ExecuteScalar().ToString();

                    // Load Inscripciones Grid
                    string query = @"
                        SELECT 
                            i.InscripcionId,
                            e.Nombre + ' ' + e.Apellido AS Estudiante,
                            m.NombreMateria AS Materia,
                            i.FechaInscripcion,
                            ISNULL(i.Calificacion, 0) AS Calificacion
                        FROM Inscripciones i
                        INNER JOIN Estudiantes e ON i.EstudianteId = e.EstudianteId
                        INNER JOIN Materias m ON i.MateriaId = m.MateriaId
                        WHERE e.Activo = 1 AND m.Activo = 1
                        ORDER BY i.FechaInscripcion DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInscripciones.DataSource = dt;
                    dgvInscripciones.Columns["InscripcionId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reportes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
