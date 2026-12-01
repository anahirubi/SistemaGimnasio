using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using CapaDatos;

namespace CapaLogica
{
    public class logMaquina
    {
        #region Singleton

        private static readonly logMaquina _instancia =
            new logMaquina();

        public static logMaquina Instancia
        {
            get
            {
                return _instancia;
            }
        }

        #endregion

        #region Metodos

        // LISTAR
        public List<entMaquina> ListarMaquina()
        {
            return datMaquina.Instancia.ListarMaquina();
        }

        // INSERTAR
        public void InsertarMaquina(entMaquina maq)
        {
            datMaquina.Instancia.InsertarMaquina(maq);
        }

        // EDITAR
        public void EditarMaquina(entMaquina maq)
        {
            datMaquina.Instancia.EditarMaquina(maq);
        }

        // DESACTIVAR
        public void DesactivarMaquina(entMaquina maq)
        {
            datMaquina.Instancia.DesactivarMaquina(maq);
        }

        #endregion
    }
}
