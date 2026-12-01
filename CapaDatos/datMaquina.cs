using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class datMaquina
    {
        #region Singleton

        private static readonly datMaquina _instancia =
            new datMaquina();

        public static datMaquina Instancia
        {
            get { return _instancia; }
        }

        #endregion

        #region Metodos

        // LISTAR MAQUINAS
        public List<entMaquina> ListarMaquina()
        {
            List<entMaquina> lista = new List<entMaquina>();

            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spListaMaquina", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            entMaquina maq = new entMaquina();

                            maq.MaquinaID = Convert.ToInt32(dr["MaquinaID"]);

                            maq.CategoriaID = Convert.ToInt32(dr["CategoriaID"]);
                            maq.NombreCategoria = dr["NombreCategoria"] == DBNull.Value
                                ? "" : dr["NombreCategoria"].ToString();

                            maq.Nombre = dr["Nombre"] == DBNull.Value
                                ? "" : dr["Nombre"].ToString();

                            maq.ZonaID = Convert.ToInt32(dr["ZonaID"]);
                            maq.NombreZona = dr["NombreZona"] == DBNull.Value
                                ? "" : dr["NombreZona"].ToString();

                            maq.Marca = dr["Marca"] == DBNull.Value
                                ? "" : dr["Marca"].ToString();

                            maq.Modelo = dr["Modelo"] == DBNull.Value
                                ? "" : dr["Modelo"].ToString();

                            maq.FechaAdquision = dr["FechaAdquision"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["FechaAdquision"]);

                            maq.Codigo = dr["Codigo"] == DBNull.Value
                                ? "" : dr["Codigo"].ToString();

                            maq.Estado = dr["Estado"] != DBNull.Value
                                && Convert.ToBoolean(dr["Estado"]);

                            lista.Add(maq);
                        }
                    }
                }
            }

            return lista;
        }

        // INSERTAR MAQUINA
        public bool InsertarMaquina(entMaquina maq)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spInsertaMaquina", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@CategoriaID", SqlDbType.Int).Value =
                        maq.CategoriaID;

                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                        (object)maq.Nombre ?? DBNull.Value;

                    cmd.Parameters.Add("@ZonaID", SqlDbType.Int).Value =
                        maq.ZonaID;

                    cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 50).Value =
                        (object)maq.Marca ?? DBNull.Value;

                    cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 50).Value =
                        (object)maq.Modelo ?? DBNull.Value;

                    cmd.Parameters.Add("@FechaAdquision", SqlDbType.Date).Value =
                        (object)maq.FechaAdquision ?? DBNull.Value;

                    cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value =
                        (object)maq.Codigo ?? DBNull.Value;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        // EDITAR MAQUINA
        public bool EditarMaquina(entMaquina maq)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spEditaMaquina", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaquinaID", SqlDbType.Int).Value =
                        maq.MaquinaID;

                    cmd.Parameters.Add("@CategoriaID", SqlDbType.Int).Value =
                        maq.CategoriaID;

                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                        (object)maq.Nombre ?? DBNull.Value;

                    cmd.Parameters.Add("@ZonaID", SqlDbType.Int).Value =
                        maq.ZonaID;

                    cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 50).Value =
                        (object)maq.Marca ?? DBNull.Value;

                    cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 50).Value =
                        (object)maq.Modelo ?? DBNull.Value;

                    cmd.Parameters.Add("@FechaAdquision", SqlDbType.Date).Value =
                        (object)maq.FechaAdquision ?? DBNull.Value;

                    cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value =
                        (object)maq.Codigo ?? DBNull.Value;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        // DESACTIVAR MAQUINA
        public bool DesactivarMaquina(entMaquina maq)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spDesactivaMaquina", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaquinaID", SqlDbType.Int).Value =
                        maq.MaquinaID;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        #endregion
    }
}
