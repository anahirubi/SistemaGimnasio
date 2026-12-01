using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatDetalleRutina
    {
        private Conexion conexion = new Conexion();

        public void Registrar(DetalleRutina detalle)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarDetalleRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RutinaID", detalle.RutinaID);
                cmd.Parameters.AddWithValue("@DiaSemana", detalle.DiaSemana);
                cmd.Parameters.AddWithValue("@NombreEjercicio", detalle.NombreEjercicio);
                cmd.Parameters.AddWithValue("@Series", detalle.Series);
                cmd.Parameters.AddWithValue("@Repeticiones", detalle.Repeticiones);
                cmd.Parameters.AddWithValue("@Descanso", detalle.Descanso);
                cmd.Parameters.AddWithValue("@OrdenEjercicio", detalle.OrdenEjercicio);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar(int rutinaID)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ListarDetallesRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RutinaID", rutinaID);

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public void Actualizar(DetalleRutina detalle)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ActualizarDetalleRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DetalleRutinaID", detalle.DetalleRutinaID);
                cmd.Parameters.AddWithValue("@DiaSemana", detalle.DiaSemana);
                cmd.Parameters.AddWithValue("@NombreEjercicio", detalle.NombreEjercicio);
                cmd.Parameters.AddWithValue("@Series", detalle.Series);
                cmd.Parameters.AddWithValue("@Repeticiones", detalle.Repeticiones);
                cmd.Parameters.AddWithValue("@Descanso", detalle.Descanso);
                cmd.Parameters.AddWithValue("@OrdenEjercicio", detalle.OrdenEjercicio);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int detalleRutinaID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarDetalleRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleRutinaID", detalleRutinaID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}