using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace LIBRERIA
{
    internal class Conexion
    {
        private static string cadena =
            "Server=localhost\\SQLEXPRESS; Database=BibliotecaFinal; Integrated Security=True;";

        public static SqlConnection ObtenerConexion()
        {
            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }
    }
}
