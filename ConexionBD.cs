using MySql.Data.MySqlClient;

namespace SistemaGestion
{
    public class ConexionBD
    {
        private string cadenaConexion =
            "Server=127.0.0.1;Port=3307;Database=mecanica;Uid=root;Pwd=;";

        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            return conexion;
        }
    }
}