using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class datCategoria
    {
        #region Singleton

        private static readonly datCategoria _instancia =
            new datCategoria();

        public static datCategoria Instancia
        {
            get { return _instancia; }
        }

        #endregion

        #region Metodos

        // LISTAR CATEGORIAS
        public List<entCategoria> ListarCategoria()
        {
            List<entCategoria> lista = new List<entCategoria>();

            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spListaCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            entCategoria cat = new entCategoria();

                            cat.CategoriaID = Convert.ToInt32(dr["CategoriaID"]);
                            cat.Codigo = dr["Codigo"] == DBNull.Value ? "" : dr["Codigo"].ToString();
                            cat.Nombre = dr["Nombre"] == DBNull.Value ? "" : dr["Nombre"].ToString();
                            cat.Descripcion = dr["Descripcion"] == DBNull.Value ? "" : dr["Descripcion"].ToString();
                            cat.Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]);

                            lista.Add(cat);
                        }
                    }
                }
            }

            return lista;
        }

        // INSERTAR CATEGORIA
        public bool InsertarCategoria(entCategoria cat)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spInsertaCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value =
                        (object)cat.Codigo ?? DBNull.Value;

                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                        (object)cat.Nombre ?? DBNull.Value;

                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 200).Value =
                        (object)cat.Descripcion ?? DBNull.Value;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        // EDITAR CATEGORIA
        public bool EditarCategoria(entCategoria cat)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spEditaCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@CategoriaID", SqlDbType.Int).Value =
                        cat.CategoriaID;

                    cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 20).Value =
                        (object)cat.Codigo ?? DBNull.Value;

                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                        (object)cat.Nombre ?? DBNull.Value;

                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 200).Value =
                        (object)cat.Descripcion ?? DBNull.Value;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        // DESACTIVAR CATEGORIA
        public bool DesactivarCategoria(entCategoria cat)
        {
            using (SqlConnection cn = new Conexion().ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("spDesactivaCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@CategoriaID", SqlDbType.Int).Value =
                        cat.CategoriaID;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
        }

        #endregion
    }
}
