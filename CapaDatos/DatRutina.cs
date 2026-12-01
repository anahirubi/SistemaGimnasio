using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatRutina
    {
        private Conexion conexion = new Conexion();

        public void Registrar(Rutina rutina)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsignacionEntrenadorID", rutina.AsignacionEntrenadorID);
                cmd.Parameters.AddWithValue("@EvaluacionFisicaID", (object)rutina.EvaluacionFisicaID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NombreRutina", rutina.NombreRutina);
                cmd.Parameters.AddWithValue("@Objetivo", rutina.Objetivo);
                cmd.Parameters.AddWithValue("@FechaCreacion", rutina.FechaCreacion);
                cmd.Parameters.AddWithValue("@FechaInicio", rutina.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", (object)rutina.FechaFin ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ListarRutinas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public DataTable Buscar(int rutinaID)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_BuscarRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RutinaID", rutinaID);

                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public void Actualizar(Rutina rutina)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_ActualizarRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RutinaID", rutina.RutinaID);
                cmd.Parameters.AddWithValue("@AsignacionEntrenadorID", rutina.AsignacionEntrenadorID);
                cmd.Parameters.AddWithValue("@EvaluacionFisicaID", (object)rutina.EvaluacionFisicaID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NombreRutina", rutina.NombreRutina);
                cmd.Parameters.AddWithValue("@Objetivo", rutina.Objetivo);
                cmd.Parameters.AddWithValue("@FechaInicio", rutina.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", (object)rutina.FechaFin ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Deshabilitar(int rutinaID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("usp_DeshabilitarRutina", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RutinaID", rutinaID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}