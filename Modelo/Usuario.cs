using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;

namespace Modelo
{
    public class Usuario
    {
        private int id;
        private string nombre;
        private string email;
        private string clave;
        private int rolId;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Email { get => email; set => email = value; }
        public string Clave { get => clave; set => clave = value; }
        public int RolId { get => rolId; set => rolId = value; }

        public bool RegistrarUsuario()
        {
            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string consulta = "INSERT INTO usuarios (NombreUsuario, EmailUsuario, claveUsuario, RolID) VALUES (@nombre, @email, @clave, @rol_id)";
                SqlCommand insertar = new SqlCommand(consulta, conexion);
                insertar.Parameters.AddWithValue("@nombre", nombre);
                insertar.Parameters.AddWithValue("@email", email);
                insertar.Parameters.AddWithValue("@clave", clave);
                insertar.Parameters.AddWithValue("@rol_id", rolId);
                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Este usuario ya existe.\nUtilice otro correo electrónico.");
                return false;
            }
        }
        public bool VerificarLogin (string correo, string clave)
        {
            string hashenDB= string.Empty;
            SqlConnection conn = ConexionDB.conectar();
            string query = "select claveUsuario from Usuarios where EmailUsuario = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            MessageBox.Show("executeescalar"+cmd.ExecuteScalar());
            if (cmd.ExecuteScalar() == null)
            {
                return false;
            }
            else
            {
                hashenDB=cmd.ExecuteScalar().ToString();
                return BCrypt.Net.BCrypt.Verify(clave, hashenDB);
            }
        }
        public static DataTable cargarRoles()
        {
            SqlConnection connection = ConexionDB.conectar();
            string querycargar = "SELECT * FROM Roles";
            SqlDataAdapter adapter = new SqlDataAdapter(querycargar, connection);
            DataTable roles = new DataTable();
            adapter.Fill(roles);
            return roles;
        }
    }
}
