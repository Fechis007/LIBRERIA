using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LIBRERIA
{
    public partial class FormMenuUsuario : Form
    {
        private string usuarioActual;
        public FormMenuUsuario(string usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
        }
        private void BtnConsultarLibros_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Libros WHERE Disponible = 1";
                
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDatos.DataSource = dt;
            }
        }
        private void BtnRentarLibro_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                int idLibro = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells["Id_Libro"].Value);

                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    SqlTransaction tran = con.BeginTransaction();

                    try
                    {
                        // Insertar préstamo
                        string insertQuery = @"INSERT INTO Prestamos (Id_Usuario, Id_Libro) 
                                       VALUES ((SELECT Id_Usuario FROM Usuarios WHERE Nombre=@usuario), @idLibro)";
                        SqlCommand cmd1 = new SqlCommand(insertQuery, con, tran);
                        cmd1.Parameters.AddWithValue("@usuario", usuarioActual);
                        cmd1.Parameters.AddWithValue("@idLibro", idLibro);
                        cmd1.ExecuteNonQuery();

                        // Marcar libro como NO disponible
                        string updateQuery = "UPDATE Libros SET Disponible = 0 WHERE Id_Libro = @idLibro";
                        SqlCommand cmd2 = new SqlCommand(updateQuery, con, tran);
                        cmd2.Parameters.AddWithValue("@idLibro", idLibro);
                        cmd2.ExecuteNonQuery();

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        MessageBox.Show("Error al rentar libro");
                        return;
                    }
                }

                MessageBox.Show("Libro rentado correctamente");
                BtnConsultarLibros_Click(null, null); // refrescar tabla
            }
            else
            {
                MessageBox.Show("Selecciona un libro para rentar");
            }
        }
        private void BtnVerMisRentas_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = @"SELECT p.Id_Prestamo,p.Id_Libro, l.Titulo, l.Editorial, l.Num_Paginas, p.Fecha_Prestamo, p.Fecha_Devolucion
                                 FROM Prestamos p
                                 INNER JOIN Usuarios u ON p.Id_Usuario = u.Id_Usuario
                                 INNER JOIN Libros l ON p.Id_Libro = l.Id_Libro
                                 WHERE u.Nombre=@usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@usuario", usuarioActual);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDatos.DataSource = dt;
                dgvDatos.Columns["Id_Libro"].Visible = false;

            }
        }
        private void FormMenuUsuario_Load(object sender, EventArgs e)
        {
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.MultiSelect = false;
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
        private void btnDevolucion_Click(object sender, EventArgs e)
        {
            if (!dgvDatos.Columns.Contains("Id_Prestamo"))
            {
                MessageBox.Show("Primero ve a 'Ver Mis Rentas' para seleccionar cuál devolver.");
                BtnVerMisRentas_Click(null, null);
                return;
            }

            if (dgvDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un préstamo para devolver.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "¿Deseas devolver este libro?",
                "Confirmar devolución",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            int idPrestamo = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells["Id_Prestamo"].Value);

            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // Obtener ID del libro
                    string getLibro = "SELECT Id_Libro FROM Prestamos WHERE Id_Prestamo = @id";
                    SqlCommand cmd1 = new SqlCommand(getLibro, con, tran);
                    cmd1.Parameters.AddWithValue("@id", idPrestamo);
                    int idLibro = (int)cmd1.ExecuteScalar();

                    // Marcar libro como disponible
                    string updateLibro = "UPDATE Libros SET Disponible = 1 WHERE Id_Libro = @idLibro";
                    SqlCommand cmd2 = new SqlCommand(updateLibro, con, tran);
                    cmd2.Parameters.AddWithValue("@idLibro", idLibro);
                    cmd2.ExecuteNonQuery();

                    // Registrar devolución
                    string updatePrestamo = "UPDATE Prestamos SET Fecha_Devolucion = GETDATE() WHERE Id_Prestamo = @id";
                    SqlCommand cmd3 = new SqlCommand(updatePrestamo, con, tran);
                    cmd3.Parameters.AddWithValue("@id", idPrestamo);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    MessageBox.Show("Error al devolver el libro.");
                    return;
                }
            }
            MessageBox.Show("Libro devuelto correctamente.");
            BtnVerMisRentas_Click(null, null); // refrescar lista
        }
    }
}
