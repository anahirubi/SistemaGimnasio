using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogDetalleRutina
    {
        private DatDetalleRutina datos = new DatDetalleRutina();

        public void Registrar(DetalleRutina detalle)
        {
            datos.Registrar(detalle);
        }

        public DataTable Listar(int rutinaID)
        {
            return datos.Listar(rutinaID);
        }

        public void Actualizar(DetalleRutina detalle)
        {
            datos.Actualizar(detalle);
        }

        public void Eliminar(int detalleRutinaID)
        {
            datos.Eliminar(detalleRutinaID);
        }
    }
}
