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
    public partial class DevolucionForm : Form
    {
        public DevolucionForm()
        {
            InitializeComponent();
        }
        Conexion inicializadorDeConexion = new Conexion();
        SqlConnection conectar = Conexion.cnx;
        private void btnDevolver_Click(object sender, EventArgs e)
        {
           
            string nombreLibro = txtNombreLibro.Text.Trim();

            if (string.IsNullOrEmpty(nombreLibro))
            {
                MessageBox.Show("Por favor ingrese el nombre del libro.");
                return;
            }

           
                try
                {
                    conectar.Open();

                    string query = "UPDATE Libros SET Estado = 'Disponible' WHERE Nombre = @nombreLibro";

                    using (SqlCommand cmd = new SqlCommand(query, conectar))
                    {
                        cmd.Parameters.AddWithValue("@nombreLibro", nombreLibro);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Libro devuelto con éxito. Estado actualizado a Disponible.");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el libro especificado.");
                        }
                    }
                    conectar.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al devolver el libro: " + ex.Message);
                }
           // }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtNombreLibro.Text = "";
            txtNombreUsuario.Text = "";
            txtApellidoUsuario.Text = "";
            txtCarnet.Text = "";
            txtCarrera.Text = "";
        }

        private void btnRegresarMenu_Click(object sender, EventArgs e)
        {
            MenuPrincipalForm bt3 = new MenuPrincipalForm();
            bt3.Show();
            this.Hide();
        }
    }
}
