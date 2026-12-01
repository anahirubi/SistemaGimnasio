using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogCliente
    {
        private DatCliente datos = new DatCliente();

        public void Registrar(Cliente cliente)
        {
            datos.Registrar(cliente);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }

        public DataTable Buscar(int clienteID)
        {
            return datos.Buscar(clienteID);
        }

        public void Actualizar(Cliente cliente)
        {
            datos.Actualizar(cliente);
        }

        public void Deshabilitar(int clienteID)
        {
            datos.Deshabilitar(clienteID);
        }
    }
}