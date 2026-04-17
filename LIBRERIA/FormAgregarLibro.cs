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
    public partial class FormAgregarLibro : Form
    {
        private ComboBox cmbAutor, cmbCategoria;
        private NumericUpDown nudNumPaginas;
        private Button btnSubmit;

        public FormAgregarLibro()
        {
            InitializeComponent();
            SetPlaceholders();

            this.Shown += (sender, args) =>
            {
                this.BeginInvoke((Action)(() => this.ActiveControl = null));
            };

            int startY = 120;

            // Crear cmbAutor antes
            cmbAutor = new ComboBox();
            cmbAutor.Width = 300;
            cmbAutor.Location = new Point((this.ClientSize.Width - cmbAutor.Width) / 2, startY);
            this.Controls.Add(cmbAutor);

            startY += 50;

            // Crear cmbCategoria antes
            cmbCategoria = new ComboBox();
            cmbCategoria.Width = 300;
            cmbCategoria.Location = new Point((this.ClientSize.Width - cmbCategoria.Width) / 2, startY);
            this.Controls.Add(cmbCategoria);

            // Ahora sí carga los datos
            CargarAutoresYCategorias();

            startY += 50;

            // ===== NumPaginas =====
            nudNumPaginas = new NumericUpDown();
            nudNumPaginas.Width = 250;
            nudNumPaginas.Location = new Point((this.ClientSize.Width - nudNumPaginas.Width) / 2, startY);
            nudNumPaginas.Minimum = 1;
            nudNumPaginas.Maximum = 5000;
            this.Controls.Add(nudNumPaginas);

            startY += 60;

            // ===== Submit =====
            btnSubmit = new Button();
            btnSubmit.Text = "Agregar Libro";
            btnSubmit.Width = 120;
            btnSubmit.Height = 35;
            btnSubmit.Location = new Point((this.ClientSize.Width - btnSubmit.Width) / 2, startY);
            btnSubmit.BackColor = Color.RoyalBlue;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);
        }
        // ===== Placeholders =====
        private void SetPlaceholders()
        {
            // Título
            txtTitulo.Text = "Título del libro";
            txtTitulo.ForeColor = Color.Gray;
            txtTitulo.GotFocus += (s, e) =>
            {
                if (txtTitulo.Text == "Título del libro")
                {
                    txtTitulo.Text = "";
                    txtTitulo.ForeColor = Color.Black;
                }
            };
            txtTitulo.LostFocus += (s, e) =>
            {
                if (txtTitulo.Text == "")
                {
                    txtTitulo.Text = "Título del libro";
                    txtTitulo.ForeColor = Color.Black;
                }
            };

            // Editorial
            txtEditorial.Text = "Editorial";
            txtEditorial.ForeColor = Color.Gray;
            txtEditorial.GotFocus += (s, e) =>
            {
                if (txtEditorial.Text == "Editorial")
                {
                    txtEditorial.Text = "";
                    txtEditorial.ForeColor = Color.Black;
                }
            };
            txtEditorial.LostFocus += (s, e) =>
            {
                if (txtEditorial.Text == "")
                {
                    txtEditorial.Text = "Editorial";
                    txtEditorial.ForeColor = Color.Black;
                }
            };
        }
        // ===== Cargar autores y categorías =====
        private void CargarAutoresYCategorias()
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                // Autores
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id_Autor, Nombre FROM Autores", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbAutor.DataSource = dt;
                cmbAutor.DisplayMember = "Nombre";
                cmbAutor.ValueMember = "Id_Autor";

                // Categorías
                SqlDataAdapter da2 = new SqlDataAdapter("SELECT Id_Categoria, Nombre FROM Categorias", con);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                cmbCategoria.DataSource = dt2;
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "Id_Categoria";
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            FormMenuAdmin fma = new FormMenuAdmin();
            fma.Show();
            this.Hide();
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    if (cmbAutor.SelectedValue == null || cmbCategoria.SelectedValue == null)
                    {
                        MessageBox.Show("Debes seleccionar un autor y una categoría.");
                        return;
                    }
                    string query = "INSERT INTO Libros (Titulo, Id_Autor, Id_Categoria, Editorial, Num_Paginas) " +
                                   "VALUES (@Titulo, @Autor, @Categoria, @Editorial, @Paginas)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                    cmd.Parameters.AddWithValue("@Autor", cmbAutor.SelectedValue);
                    cmd.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedValue);
                    cmd.Parameters.AddWithValue("@Editorial", txtEditorial.Text);
                    cmd.Parameters.AddWithValue("@Paginas", nudNumPaginas.Value);

                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        MessageBox.Show("Libro agregado correctamente");
                        txtTitulo.Text = "Titulo del libro";
                        txtTitulo.ForeColor = Color.Gray;

                        txtEditorial.Text = "Editorial";
                        txtTitulo.ForeColor = Color.Gray;

                        cmbAutor.SelectedIndex = -1;
                        cmbCategoria.SelectedIndex = -1;
                        nudNumPaginas.Value = -1;
                    }
                    else
                    {
                        MessageBox.Show("No se pudo agregar el libro");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar libro: " + ex.Message);
            }
        }
    }
}
