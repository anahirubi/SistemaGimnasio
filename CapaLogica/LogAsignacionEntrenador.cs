using CapaDatos;
using CapaEntidad;
using System;
using System.Data;

namespace CapaLogica
{
    public class LogAsignacionEntrenador
    {
        private DatAsignacionEntrenador datos = new DatAsignacionEntrenador();

        public void Registrar(AsignacionEntrenador asignacion)
        {
            datos.Registrar(asignacion);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }

        public DataTable Buscar(int asignacionID)
        {
            return datos.Buscar(asignacionID);
        }

        public void Actualizar(AsignacionEntrenador asignacion)
        {
            datos.Actualizar(asignacion);
        }

        public void Cancelar(int asignacionID)
        {
            datos.Cancelar(asignacionID);
        }

        public DataTable BuscarClientePorDocumentoNombre(string busqueda)
        {
            return datos.BuscarClientePorDocumentoNombre(busqueda);
        }

        public DataTable ConsultarMembresiaVigente(int clienteID)
        {
            return datos.ConsultarMembresiaVigente(clienteID);
        }

        public bool VerificarDisponibilidad(
          int entrenadorID,
          DateTime fechaInicio,
          DateTime? fechaFin,
            int? asignacionEntrenadorID = null)
        {
            return datos.VerificarDisponibilidad(
                entrenadorID,
                fechaInicio,
                fechaFin,
                asignacionEntrenadorID);
        }
    }

}