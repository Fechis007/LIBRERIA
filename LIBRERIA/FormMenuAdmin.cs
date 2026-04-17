using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LIBRERIA
{
    public partial class FormMenuAdmin : Form
    {
        public FormMenuAdmin()
        {
            InitializeComponent();
        }
        private void RefreshLibros()
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Libros";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDatos.DataSource = dt;
                dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDatos.MultiSelect = false;
            }
        }
        private void btnConsultarLibro_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Libros";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDatos.DataSource = dt;
            }
        }
        private void BtnAgregarLibro_Click(object sender, EventArgs e)
        {
            FormAgregarLibro fa = new FormAgregarLibro();
            fa.Show();
            this.Hide();
        }

        private void btnModificarLibro_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un libro primero.");
                return;
            }

            // Tomar valores reales que están en tu tabla Libros
            int id = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells["Id_Libro"].Value);
            string titulo = dgvDatos.SelectedRows[0].Cells["Titulo"].Value.ToString();
            int idAutor = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells["Id_Autor"].Value);
            int idCategoria = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells["Id_Categoria"].Value);
            string editorial = dgvDatos.SelectedRows[0].Cells["Editorial"].Value.ToString();
            int paginas = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells["Num_Paginas"].Value);
            bool disponible = Convert.ToBoolean(dgvDatos.SelectedRows[0].Cells["Disponible"].Value);

            // Crear el form modificar
            FormModificarLibro frm = new FormModificarLibro();

            // Mandarle los datos
            frm.CargarDatosLibro(id, titulo, idAutor, idCategoria, editorial, paginas, disponible);

            // Mostrar el formulario
            frm.ShowDialog();

            // Refrescar después de guardar
            btnConsultarLibro_Click(null, null);
        }
        private void FormMenuAdmin_Load(object sender, EventArgs e)
        {
            RefreshLibros();
        }
        private void BtnEliminarLibro_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un libro para eliminar");
                return;
            }

            int idLibro = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells[0].Value);

            // Confirmación
            DialogResult r = MessageBox.Show(
                "¿Seguro que deseas eliminar este libro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r == DialogResult.No) return;

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Libros WHERE Id_Libro=@id",
                        con
                    );

                    cmd.Parameters.AddWithValue("@id", idLibro);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Libro eliminado correctamente");
                btnConsultarLibro_Click(null, null); // refresca
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al eliminar el libro: " + ex.Message);
            }
        }
        private void BtnVerRentas_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = @"SELECT p.Id_Prestamo, u.Nombre AS Usuario, l.Titulo AS Libro, p.Fecha_Prestamo, p.Fecha_Devolucion
                                 FROM Prestamos p
                                 INNER JOIN Usuarios u ON p.Id_Usuario=u.Id_Usuario
                                 INNER JOIN Libros l ON p.Id_Libro=l.Id_Libro";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDatos.DataSource = dt;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "¿Deseas regresar al Login o salir del programa?",
               "Salir",
               MessageBoxButtons.YesNoCancel,
               MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Regresar al Login
                FormLogin login = new FormLogin();
                login.Show();
                this.Close();
            }
            else if (result == DialogResult.No)
            {
                // Cerrar programa completamente
                Application.Exit();
            }
            // Cancel = no hacer nada
        }
    }
}
