using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using CapaDatos;

namespace CapaLogica
{
    public class logCategoria
    {
        #region Singleton

        private static readonly logCategoria _instancia =
            new logCategoria();

        public static logCategoria Instancia
        {
            get
            {
                return _instancia;
            }
        }

        #endregion

        #region Metodos

        // LISTAR
        public List<entCategoria> ListarCategoria()
        {
            return datCategoria.Instancia.ListarCategoria();
        }

        // INSERTAR
        public void InsertarCategoria(entCategoria cat)
        {
            datCategoria.Instancia.InsertarCategoria(cat);
        }

        // EDITAR
        public void EditarCategoria(entCategoria cat)
        {
            datCategoria.Instancia.EditarCategoria(cat);
        }

        // DESACTIVAR
        public void DesactivarCategoria(entCategoria cat)
        {
            datCategoria.Instancia.DesactivarCategoria(cat);
        }

        #endregion
    }
}
