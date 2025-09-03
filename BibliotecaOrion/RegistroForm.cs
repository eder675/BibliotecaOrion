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

namespace BibliotecaOrion
{
    public partial class RegistroForm : Form
    {
        public RegistroForm()
        {
            InitializeComponent();
        }
        Conexion inicializadorDeConexion = new Conexion();
        SqlConnection conectar = Conexion.cnx;
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void picContraseña_Click(object sender, EventArgs e)
        {

        }

        private void RegistroForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string anio = cmbAnio.SelectedItem?.ToString();
            string carnet = txtCarnet.Text;
            string carrera = cmbCarrera.SelectedItem?.ToString();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(anio) || string.IsNullOrWhiteSpace(carnet) ||
                string.IsNullOrWhiteSpace(carrera) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Por favor complete todos los campos.");
                return;
            }

           
           
                try
                {
                    conectar.Open();

                    // Validar que el nombre no esté registrado previamente
                    string validarQuery = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @nombre";
                    using (SqlCommand validarCmd = new SqlCommand(validarQuery, conectar))
                    {
                        validarCmd.Parameters.AddWithValue("@nombre", nombre);
                        int count = (int)validarCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Ya existe un usuario con ese nombre. Intenta con otro.");
                            return;
                        }
                    }

                    // Insertar nuevo usuario
                    string query = @"INSERT INTO Usuarios (Nombre, Apellido, Anio, Carnet, Carrera, Contrasena)
                             VALUES (@nombre, @apellido, @anio, @carnet, @carrera, @contrasena)";

                    using (SqlCommand cmd = new SqlCommand(query, conectar))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@apellido", apellido);
                        cmd.Parameters.AddWithValue("@anio", anio);
                        cmd.Parameters.AddWithValue("@carnet", carnet);
                        cmd.Parameters.AddWithValue("@carrera", carrera);
                        cmd.Parameters.AddWithValue("@contrasena", contrasena);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Usuario registrado con éxito.");
                        conectar.Close();
                        // Limpiar campos
                        btnLimpiar_Click(sender, e);

                        // Ir al menú principal (opcional)
                        MenuPrincipalForm menu = new MenuPrincipalForm();
                        menu.Show();
                        this.Hide();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar: " + ex.Message);
                }
           // }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCarnet.Text = "";
            txtContrasena.Text = "";

            cmbCarrera.SelectedIndex = -1;
            cmbAnio.SelectedIndex = -1;
        }
    }
}
