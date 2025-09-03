using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaOrion
{
    internal class Conexion
    {
        public static SqlConnection cnx;
        public Conexion()
        {
            string connectionString = "Server=PC_de_Eder;Database=BibliotecaOrionDB;Trusted_Connection=True;";
            cnx = new SqlConnection(connectionString);
        }
        public SqlConnection GetSqlConnection()
        {
            
            return cnx; 
        }
        
    }
}