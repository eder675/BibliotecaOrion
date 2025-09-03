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
    public partial class PrestamoLibro : Form
    {
        public PrestamoLibro()
        {
            InitializeComponent();
        }
        Conexion inicializadorDeConexion = new Conexion();
        SqlConnection conectar = Conexion.cnx;
        private void btnRegresarMenu_Click(object sender, EventArgs e)
        {
            MenuPrincipalForm bt3 = new MenuPrincipalForm();
            bt3.Show();
            this.Hide();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtNombreLibro.Text = "";
            txtNombreUsuario.Text = "";
            txtApellidoUsuario.Text = "";
            txtCarnet.Text = "";
            txtCarrera.Text = "";
       
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            

            string nombreUsuario = txtNombreUsuario.Text.Trim();
            string apellidoUsuario = txtApellidoUsuario.Text.Trim();
            string nombreLibro = txtNombreLibro.Text.Trim();
            string carnet = txtCarnet.Text.Trim();
            string carrera = txtCarrera.Text.Trim();

            if (string.IsNullOrEmpty(nombreUsuario) || string.IsNullOrEmpty(apellidoUsuario) ||
                string.IsNullOrEmpty(nombreLibro) || string.IsNullOrEmpty(carnet) || string.IsNullOrEmpty(carrera))
            {
                MessageBox.Show("Por favor complete todos los campos.");
                return;
            }

          

                try
                {
                    conectar.Open();

                    // Insertar el préstamo sin enviar la fecha, que se pone automática en SQL
                    string insertPrestamo = "INSERT INTO Prestamos (NombreUsuario, ApellidoUsuario, LibroPrestado, Carnet, Carrera) " +
                                            "VALUES (@nombreUsuario, @apellidoUsuario, @nombreLibro, @carnet, @carrera)";

                    using (SqlCommand cmd = new SqlCommand(insertPrestamo, conectar))
                    {
                        cmd.Parameters.AddWithValue("@nombreUsuario", nombreUsuario);
                        cmd.Parameters.AddWithValue("@apellidoUsuario", apellidoUsuario);
                        cmd.Parameters.AddWithValue("@nombreLibro", nombreLibro);
                        cmd.Parameters.AddWithValue("@carnet", carnet);
                        cmd.Parameters.AddWithValue("@carrera", carrera);

                        cmd.ExecuteNonQuery();
                        conectar.Close();
                }

                    // Actualizar estado del libro a 'No disponible'
                    string updateLibro = "UPDATE Libros SET Estado = 'No disponible' WHERE Nombre = @nombreLibro";
                    conectar.Open(); 
                    using (SqlCommand cmdUpdate = new SqlCommand(updateLibro, conectar))
                    {
                        cmdUpdate.Parameters.AddWithValue("@nombreLibro", nombreLibro);
                        int rowsAffected = cmdUpdate.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("No se encontró el libro especificado para actualizar el estado.");
                        }
                        else
                        {
                            MessageBox.Show("Préstamo registrado y estado del libro actualizado.");
                        }
                    }
                    conectar.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al procesar el préstamo: " + ex.Message);
                }
            

        }
        }
}
