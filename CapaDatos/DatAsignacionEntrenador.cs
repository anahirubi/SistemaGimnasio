using CapaEntidad;
using System;
using System.Data;
using System.Data.SqlClient;


namespace CapaDatos
{
    public class DatAsignacionEntrenador
    {
        private Conexion conexion = new Conexion();

        public void Registrar(AsignacionEntrenador asignacion)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarAsignacionEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ClienteID", asignacion.ClienteID);
                cmd.Parameters.AddWithValue("@EntrenadorID", asignacion.EntrenadorID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);
                cmd.Parameters.AddWithValue("@FechaInicio", asignacion.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", (object)asignacion.FechaFin ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ListarAsignacionesEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public DataTable Buscar(int asignacionID)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_BuscarAsignacionEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionEntrenadorID", asignacionID);

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public void Actualizar(AsignacionEntrenador asignacion)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ActualizarAsignacionEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsignacionEntrenadorID", asignacion.AsignacionEntrenadorID);
                cmd.Parameters.AddWithValue("@ClienteID", asignacion.ClienteID);
                cmd.Parameters.AddWithValue("@EntrenadorID", asignacion.EntrenadorID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);
                cmd.Parameters.AddWithValue("@FechaInicio", asignacion.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", (object)asignacion.FechaFin ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Cancelar(int asignacionID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_CancelarAsignacionEntrenador", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionEntrenadorID", asignacionID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable BuscarClientePorDocumentoNombre(string busqueda)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_BuscarClientePorDocumentoNombre", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Busqueda", busqueda);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(tabla);
                    }
                }
            }

            return tabla;
        }

        public DataTable ConsultarMembresiaVigente(int clienteID)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ConsultarMembresiaVigenteCliente", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteID", clienteID);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(tabla);
                    }
                }
            }

            return tabla;
        }


        public bool VerificarDisponibilidad(
           int entrenadorID,
           DateTime fechaInicio,
            DateTime? fechaFin,
           int? asignacionEntrenadorID = null)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_VerificarDisponibilidadEntrenador", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EntrenadorID", entrenadorID);
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue(
                        "@FechaFin",
                        (object)fechaFin ?? DBNull.Value);

                    cmd.Parameters.AddWithValue(
                        "@AsignacionEntrenadorID",
                        (object)asignacionEntrenadorID ?? DBNull.Value);

                    cn.Open();

                    return Convert.ToBoolean(cmd.ExecuteScalar());
                }
            }
        }
    }
}
