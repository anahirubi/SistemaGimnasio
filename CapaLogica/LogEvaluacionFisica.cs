using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogEvaluacionFisica
    {
        private DatEvaluacionFisica datos = new DatEvaluacionFisica();

        public DataTable ListarAsignaciones()
        {
            return datos.ListarAsignaciones();
        }

        public bool ValidarMembresiaVigente(int clienteID)
        {
            return datos.ValidarMembresiaVigente(clienteID);
        }

        public void Registrar(EvaluacionFisica evaluacion)
        {
            datos.Registrar(evaluacion);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }
    }
}