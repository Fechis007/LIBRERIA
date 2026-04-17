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
    public partial class FormModificarLibro : Form
    {
        private TextBox txtTitulo;
        private ComboBox cmbAutor;
        private ComboBox cmbCategoria;
        private TextBox txtEditorial;
        private TextBox txtPaginas;
        private CheckBox chkDisponible;

        private Button btnGuardar;
        private Button btnCancelar;

        private int idLibroModificar = 0;
        public FormModificarLibro()
        {
            InitializeComponent();
            this.Text = "Modificar Libro";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            CrearControles();
            CargarAutoresYCategorias();

        }
        private void CrearControles()
        {
            Label lblTitulo = new Label() { Text = "Título:", Location = new Point(30, 30) };
            txtTitulo = new TextBox() { Location = new Point(150, 25), Width = 200 };

            Label lblAutor = new Label() { Text = "Autor:", Location = new Point(30, 80) };
            cmbAutor = new ComboBox() { Location = new Point(150, 75), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblCategoria = new Label() { Text = "Categoría:", Location = new Point(30, 130) };
            cmbCategoria = new ComboBox() { Location = new Point(150, 125), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblEditorial = new Label() { Text = "Editorial:", Location = new Point(30, 180) };
            txtEditorial = new TextBox() { Location = new Point(150, 175), Width = 200 };

            Label lblPaginas = new Label() { Text = "Páginas:", Location = new Point(30, 230) };
            txtPaginas = new TextBox() { Location = new Point(150, 225), Width = 200 };

            chkDisponible = new CheckBox()
            {
                Text = "Disponible",
                Location = new Point(150, 270),
                AutoSize = true
            };

            btnGuardar = new Button()
            {
                Text = "Guardar Cambios",
                Location = new Point(50, 330),
                Width = 130,
                Height = 40
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnCancelar = new Button()
            {
                Text = "Cancelar",
                Location = new Point(200, 330),
                Width = 130,
                Height = 40
            };
            btnCancelar.Click += (s, e) => this.Close();

            // Agregar controles al form
            this.Controls.Add(lblTitulo);
            this.Controls.Add(txtTitulo);
            this.Controls.Add(lblAutor);
            this.Controls.Add(cmbAutor);
            this.Controls.Add(lblCategoria);
            this.Controls.Add(cmbCategoria);
            this.Controls.Add(lblEditorial);
            this.Controls.Add(txtEditorial);
            this.Controls.Add(lblPaginas);
            this.Controls.Add(txtPaginas);
            this.Controls.Add(chkDisponible);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnCancelar);
        }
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
        public void CargarDatosLibro(int idLibro, string titulo, int idAutor, int idCategoria, string editorial, int paginas, bool disponible)
        {
            idLibroModificar = idLibro;
            txtTitulo.Text = titulo;
            cmbAutor.SelectedValue = idAutor;
            cmbCategoria.SelectedValue = idCategoria;
            txtEditorial.Text = editorial;
            txtPaginas.Text = paginas.ToString();
            chkDisponible.Checked = disponible;
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "UPDATE Libros SET Titulo=@t, Id_Autor=@a, Id_Categoria=@c, Editorial=@e, Num_Paginas=@p, Disponible=@d WHERE Id_Libro=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@t", txtTitulo.Text);
                cmd.Parameters.AddWithValue("@a", cmbAutor.SelectedValue);
                cmd.Parameters.AddWithValue("@c", cmbCategoria.SelectedValue);
                cmd.Parameters.AddWithValue("@e", txtEditorial.Text);
                cmd.Parameters.AddWithValue("@p", int.Parse(txtPaginas.Text));
                cmd.Parameters.AddWithValue("@d", chkDisponible.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", idLibroModificar);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Libro modificado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
