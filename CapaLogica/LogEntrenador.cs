using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogEntrenador
    {
        private DatEntrenador datos = new DatEntrenador();

        public void Registrar(Entrenador entrenador)
        {
            datos.Registrar(entrenador);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }

        public DataTable Buscar(int entrenadorID)
        {
            return datos.Buscar(entrenadorID);
        }

        public void Actualizar(Entrenador entrenador)
        {
            datos.Actualizar(entrenador);
        }

        public void Deshabilitar(int entrenadorID)
        {
            datos.Deshabilitar(entrenadorID);
        }
    }
}