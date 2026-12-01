using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogTipoDocumento
    {
        private DatTipoDocumento datos = new DatTipoDocumento();

        public void Registrar(TipoDocumento tipoDocumento)
        {
            datos.Registrar(tipoDocumento);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }
    }
}
