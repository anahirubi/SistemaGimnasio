using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class datZona
    {
        #region Singleton

        private static readonly datZona _instancia =
            new datZona();

        public static datZona Instancia
        {
            get { return _instancia; }
        }

        #endregion

        #region Metodos

        // LISTAR ZONAS
        public List<entZona> ListarZona()
        {
            List<entZona> lista = new List<entZona>();

            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spListaZona", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            entZona zona = new entZona();

                            zona.ZonaID = Convert.ToInt32(dr["ZonaID"]);
                            zona.Codigo = dr["Codigo"] == DBNull.Value
                                ? "" : dr["Codigo"].ToString();
                            zona.Nombre = dr["Nombre"] == DBNull.Value
                                ? "" : dr["Nombre"].ToString();
                            zona.Descripcion = dr["Descripcion"] == DBNull.Value
                                ? "" : dr["Descripcion"].ToString();
                            zona.Estado = dr["Estado"] != DBNull.Value
                                && Convert.ToBoolean(dr["Estado"]);

                            lista.Add(zona);
                        }
                    }
                }
            }

            return lista;
        }

        // INSERTAR ZONA
        public bool InsertarZona(entZona zona)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spInsertaZona", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value =
                        (object)zona.Codigo ?? DBNull.Value;

                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                        (object)zona.Nombre ?? DBNull.Value;

                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 200).Value =
                        (object)zona.Descripcion ?? DBNull.Value;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        // EDITAR ZONA
        public bool EditarZona(entZona zona)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spEditaZona", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@ZonaID", SqlDbType.Int).Value =
                        zona.ZonaID;

                    cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value =
                        (object)zona.Codigo ?? DBNull.Value;

                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                        (object)zona.Nombre ?? DBNull.Value;

                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 200).Value =
                        (object)zona.Descripcion ?? DBNull.Value;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        // DESACTIVAR ZONA
        public bool DesactivarZona(entZona zona)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spDesactivaZona", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@ZonaID", SqlDbType.Int).Value =
                        zona.ZonaID;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        #endregion
    }
}
