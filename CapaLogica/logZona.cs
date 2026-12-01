using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using CapaDatos;

namespace CapaLogica
{
    public class logZona
    {
        #region Singleton

        private static readonly logZona _instancia =
            new logZona();

        public static logZona Instancia
        {
            get
            {
                return _instancia;
            }
        }

        #endregion

        #region Metodos

        // LISTAR
        public List<entZona> ListarZona()
        {
            return datZona.Instancia.ListarZona();
        }

        // INSERTAR
        public void InsertarZona(entZona zona)
        {
            datZona.Instancia.InsertarZona(zona);
        }

        // EDITAR
        public void EditarZona(entZona zona)
        {
            datZona.Instancia.EditarZona(zona);
        }

        // DESACTIVAR
        public void DesactivarZona(entZona zona)
        {
            datZona.Instancia.DesactivarZona(zona);
        }

        #endregion
    }
}
