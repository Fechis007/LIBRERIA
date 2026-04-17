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
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
            SetPlaceholders();

            lblVolverLogin.ForeColor = Color.Blue;
            lblVolverLogin.Cursor = Cursors.Hand;
            lblVolverLogin.Font = new Font(lblVolverLogin.Font, FontStyle.Underline);

            this.Shown += (sender, args) =>
            {
                this.BeginInvoke((Action)(() => this.ActiveControl = null));
            };
        }
        private void SetPlaceholders()
        {
            // ===== USUARIO =====
            txtNuevoUsuario.Text = "Usuario";
            txtNuevoUsuario.ForeColor = Color.Gray;

            txtNuevoUsuario.GotFocus += (s, e) =>
            {
                if (txtNuevoUsuario.Text == "Usuario")
                {
                    txtNuevoUsuario.Text = "";
                    txtNuevoUsuario.ForeColor = Color.Black;
                }
            };

            txtNuevoUsuario.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNuevoUsuario.Text))
                {
                    txtNuevoUsuario.Text = "Usuario";
                    txtNuevoUsuario.ForeColor = Color.Gray;
                }
            };

            // ===== CONTRASEÑA =====
            txtNuevaContra.Text = "Contraseña";
            txtNuevaContra.ForeColor = Color.Gray;
            txtNuevaContra.PasswordChar = '\0';

            txtNuevaContra.GotFocus += (s, e) =>
            {
                if (txtNuevaContra.Text == "Contraseña")
                {
                    txtNuevaContra.Text = "";
                    txtNuevaContra.ForeColor = Color.Black;
                    txtNuevaContra.PasswordChar = '*';
                }
            };

            txtNuevaContra.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNuevaContra.Text))
                {
                    txtNuevaContra.PasswordChar = '\0';
                    txtNuevaContra.Text = "Contraseña";
                    txtNuevaContra.ForeColor = Color.Gray;
                }
            };

            // ===== CONFIRMAR CONTRASEÑA =====
            txtContraConfi.Text = "Confirmar contraseña";
            txtContraConfi.ForeColor = Color.Gray;
            txtContraConfi.PasswordChar = '\0';

            txtContraConfi.GotFocus += (s, e) =>
            {
                if (txtContraConfi.Text == "Confirmar contraseña")
                {
                    txtContraConfi.Text = "";
                    txtContraConfi.ForeColor = Color.Black;
                    txtContraConfi.PasswordChar = '*';
                }
            };

            txtContraConfi.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtContraConfi.Text))
                {
                    txtContraConfi.PasswordChar = '\0';
                    txtContraConfi.Text = "Confirmar contraseña";
                    txtContraConfi.ForeColor = Color.Gray;
                }
            };
        }
        private void lblVolverLogin_Click(object sender, EventArgs e)
        {
            FormLogin fr = new FormLogin();
            fr.Show();
            this.Hide();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (txtNuevoUsuario.Text == "Usuario" || string.IsNullOrWhiteSpace(txtNuevoUsuario.Text))
                {
                    MessageBox.Show("Ingresa un nombre de usuario.");
                    return;
                }

                if (txtNuevaContra.Text == "Contraseña" || string.IsNullOrWhiteSpace(txtNuevaContra.Text))
                {
                    MessageBox.Show("Ingresa una contraseña.");
                    return;
                }

                if (txtContraConfi.Text == "Confirmar contraseña" || string.IsNullOrWhiteSpace(txtContraConfi.Text))
                {
                    MessageBox.Show("Confirma tu contraseña.");
                    return;
                }
                if (txtNuevaContra.Text != txtContraConfi.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden.");
                    return;
                }
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    // Verificar si ya existe un usuario con ese nombre
                    string consulta = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @Nombre";
                    SqlCommand cmdCheck = new SqlCommand(consulta, con);
                    cmdCheck.Parameters.AddWithValue("@Nombre", txtNuevoUsuario.Text);

                    int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                    if (existe > 0)
                    {
                        MessageBox.Show("Ese usuario ya está registrado.");
                        return;
                    }

                    // Insertar el nuevo usuario con Rol USUARIO
                    string insert = "INSERT INTO Usuarios (Nombre, Contra, Rol) VALUES (@Nombre, @Contra, 'USUARIO')";
                    SqlCommand cmdInsert = new SqlCommand(insert, con);

                    cmdInsert.Parameters.AddWithValue("@Nombre", txtNuevoUsuario.Text);
                    cmdInsert.Parameters.AddWithValue("@Contra", txtNuevaContra.Text);

                    cmdInsert.ExecuteNonQuery();

                    MessageBox.Show("Usuario registrado exitosamente.");

                    // Regresar al Login
                    FormLogin fl = new FormLogin();
                    fl.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void labelTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
