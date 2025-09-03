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
    public partial class LibrosDisponibles : Form
    {
        public LibrosDisponibles()
        {
            InitializeComponent();
        }
        Conexion inicializadorDeConexion = new Conexion();
        SqlConnection conectar = Conexion.cnx;
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            {
               
                string filtro = txtBuscar.Text.Trim();

               
                    try
                    {
                        conectar.Open();
                        string query = "SELECT Nombre, Categoria, Proveedor, Editorial, Estado FROM Libros WHERE Nombre LIKE @filtro";

                        using (SqlCommand cmd = new SqlCommand(query, conectar))
                        {
                            cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable tablaFiltrada = new DataTable();
                            adapter.Fill(tablaFiltrada);
                            DgwMostrar.DataSource = tablaFiltrada;
                        }
                        conectar.Close();
                }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al buscar libros: " + ex.Message);
                    }
                
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            MenuPrincipalForm bt3 = new MenuPrincipalForm();
            bt3.Show();
            this.Hide();
        }

        private void LibrosDisponibles_Load(object sender, EventArgs e)
        {
           
                try
                {
                    conectar.Open();
                    string query = "SELECT Nombre, Categoria, Proveedor, Editorial, Estado FROM Libros";

                    using (SqlCommand cmd = new SqlCommand(query, conectar))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable tablaLibros = new DataTable();
                        adapter.Fill(tablaLibros);
                        DgwMostrar.DataSource = tablaLibros;
                    }
                    conectar.Close();
            }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los libros: " + ex.Message);
                }
            
        }

        private void DgwMostrar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
        }
    }
}
