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

namespace BibliotecaOrion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Conexion inicializadorDeConexion = new Conexion();
        SqlConnection conectar = Conexion.cnx;
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            RegistroForm bt1 = new RegistroForm();
            bt1.Show();
            this.Hide();
            {

            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string nombre = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

                try
                {
                    conectar.Open();
                    string query = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @nombre AND Contrasena = @contrasena";

                    using (SqlCommand cmd = new SqlCommand(query, conectar))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@contrasena", contrasena);

                        int count = (int)cmd.ExecuteScalar();
                        conectar.Close();
                    if (count > 0)
                        {
                            MessageBox.Show("Inicio de sesión exitoso.");
                            MenuPrincipalForm menu = new MenuPrincipalForm();
                            menu.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Nombre o contraseña incorrectos.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar: " + ex.Message);
                }
            //}
        }
    }
}