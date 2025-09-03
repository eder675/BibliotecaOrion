using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaOrion
{
    public partial class MenuPrincipalForm : Form
    {
        public MenuPrincipalForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBusquedaLibros_Click(object sender, EventArgs e)
        {
            LibrosDisponibles bt1 = new LibrosDisponibles();
            bt1.Show();
            this.Hide();
        }

        private void btnPrestamoLibros_Click(object sender, EventArgs e)
        {
            PrestamoLibro bt2 = new PrestamoLibro();
            bt2.Show();
            this.Hide();
        }

        private void btnDevolucionLibros_Click(object sender, EventArgs e)
        {
            DevolucionForm bt3 = new DevolucionForm();
            bt3.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MenuPrincipalForm_Load(object sender, EventArgs e)
        {

        }
    }
}
