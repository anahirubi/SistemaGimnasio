using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogRutina
    {
        private DatRutina datos = new DatRutina();

        public void Registrar(Rutina rutina)
        {
            datos.Registrar(rutina);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }

        public DataTable Buscar(int rutinaID)
        {
            return datos.Buscar(rutinaID);
        }

        public void Actualizar(Rutina rutina)
        {
            datos.Actualizar(rutina);
        }

        public void Deshabilitar(int rutinaID)
        {
            datos.Deshabilitar(rutinaID);
        }
    }
}