using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogEspecialidad
    {
        private DatEspecialidad datos = new DatEspecialidad();

        public void Registrar(Especialidad especialidad)
        {
            datos.Registrar(especialidad);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }
    }
}