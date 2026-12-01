using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatEntrenador
    {
        private Conexion conexion = new Conexion();

        public void Registrar(Entrenador entrenador)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre_completo", entrenador.Nombre_completo);
                cmd.Parameters.AddWithValue("@Numero_documento", entrenador.Numero_documento);
                cmd.Parameters.AddWithValue("@TipoDocumentoID", entrenador.TipoDocumentoID);
                cmd.Parameters.AddWithValue("@EspecialidadID", entrenador.EspecialidadID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ListarEntrenadores", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public DataTable Buscar(int entrenadorID)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_BuscarEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EntrenadorID", entrenadorID);

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public void Actualizar(Entrenador entrenador)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ActualizarEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EntrenadorID", entrenador.EntrenadorID);
                cmd.Parameters.AddWithValue("@Nombre_completo", entrenador.Nombre_completo);
                cmd.Parameters.AddWithValue("@Numero_documento", entrenador.Numero_documento);
                cmd.Parameters.AddWithValue("@TipoDocumentoID", entrenador.TipoDocumentoID);
                cmd.Parameters.AddWithValue("@EspecialidadID", entrenador.EspecialidadID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Deshabilitar(int entrenadorID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_DeshabilitarEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EntrenadorID", entrenadorID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}