using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class DatEvaluacionFisica
    {
        private Conexion conexion = new Conexion();

        public DataTable ListarAsignaciones()
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ListarAsignacionesParaEvaluacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
        }

        public bool ValidarMembresiaVigente(int clienteID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ValidarMembresiaVigente", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteID", clienteID);

                    cn.Open();

                    int resultado = Convert.ToInt32(cmd.ExecuteScalar());

                    return resultado > 0;
                }
            }
        }

        public void Registrar(EvaluacionFisica evaluacion)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_RegistrarEvaluacionFisica", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@AsignacionEntrenadorID",
                        evaluacion.AsignacionEntrenadorID);

                    cmd.Parameters.AddWithValue(
                        "@FechaEvaluacion",
                        evaluacion.FechaEvaluacion);

                    cmd.Parameters.AddWithValue(
                        "@Peso",
                        evaluacion.Peso);

                    cmd.Parameters.AddWithValue(
                        "@Estatura",
                        evaluacion.Estatura);

                    cmd.Parameters.AddWithValue(
                        "@PorcentajeGrasa",
                        evaluacion.PorcentajeGrasa);

                    cmd.Parameters.AddWithValue(
                        "@Observaciones",
                        string.IsNullOrWhiteSpace(evaluacion.Observaciones)
                            ? (object)DBNull.Value
                            : evaluacion.Observaciones);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable Listar()
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ListarEvaluacionesFisicas", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
        }
    }
}