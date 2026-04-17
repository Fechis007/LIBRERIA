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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            SetPlaceholders();

            lblCrearCuenta.ForeColor = Color.Blue;
            lblCrearCuenta.Cursor = Cursors.Hand;
            lblCrearCuenta.Font = new Font(lblCrearCuenta.Font, FontStyle.Underline);


            this.Shown += (sender, args) =>
            {
                this.BeginInvoke((Action)(() => this.ActiveControl = null));
            };
        }
        private void SetPlaceholders()
        {
            // Usuario
            txtUsuario.Text = "Usuario";
            txtUsuario.ForeColor = Color.Gray;

            txtUsuario.GotFocus += (s, e) =>
            {
                if (txtUsuario.Text == "Usuario")
                {
                    txtUsuario.Text = "";
                    txtUsuario.ForeColor = Color.Black;
                }
            };

            txtUsuario.LostFocus += (s, e) =>
            {
                if (txtUsuario.Text == "")
                {
                    txtUsuario.Text = "Usuario";
                    txtUsuario.ForeColor = Color.Gray;
                }
            };

            // Contraseña
            txtContra.Text = "Contraseña";
            txtContra.ForeColor = Color.Gray;
            txtContra.PasswordChar = '\0'; // desactivado para que se vea el placeholder

            txtContra.GotFocus += (s, e) =>
            {
                if (txtContra.Text == "Contraseña")
                {
                    txtContra.Text = "";
                    txtContra.ForeColor = Color.Black;
                    txtContra.PasswordChar = '*';
                }
            };

            txtContra.LostFocus += (s, e) =>
            {
                if (txtContra.Text == "")
                {
                    txtContra.PasswordChar = '\0';
                    txtContra.Text = "Contraseña";
                    txtContra.ForeColor = Color.Gray;
                }
            };
        }
        private void lblCrearCuenta_Click(object sender, EventArgs e)
        {
            FormRegistro fr = new FormRegistro();
            fr.Show();
            this.Hide();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contra = txtContra.Text;

            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "SELECT rol FROM Usuarios WHERE Nombre=@Nombre AND Contra=@Contra";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nombre", usuario);
                cmd.Parameters.AddWithValue("@Contra", contra);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string rol = result.ToString();

                    if (rol == "ADMIN")
                    {
                        MessageBox.Show("Bienvenido Administrador");
                        FormMenuAdmin fa = new FormMenuAdmin();
                        fa.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Bienvenido Usuario");
                        FormMenuUsuario fu = new FormMenuUsuario(usuario);
                        fu.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
