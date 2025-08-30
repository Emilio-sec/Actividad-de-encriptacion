using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Modelo
{
    public class ConexionDB
    {
        private static string servidor = "EmilioSantos\\SQLEXPRESS";
        private static string baseDatos= "usuariosencryptt";

        public static SqlConnection conectar()
        {
            try
            {
                string cadena = $"Data Source= {servidor}; Initial Catalog = {baseDatos};Integrated Security=true";
                SqlConnection conexion = new SqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos");
                return null;
            }
        }
    }
}
