using System.Data.SqlClient;

namespace CapaDatos
{
    public class CD_Conexion
    {
        private readonly string cadenaConexion =
            "Server=.;Database=SalonDeBelleza;Trusted_Connection=True;";

        public SqlConnection AbrirConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);

            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();

            return conexion;
        }

        public void CerrarConexion(SqlConnection conexion)
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
        }
    }
}



