using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entMaquina
    {
        public int MaquinaID { get; set; }

        public int CategoriaID { get; set; }
        public string NombreCategoria { get; set; }

        public string Nombre { get; set; }

        public int ZonaID { get; set; }
        public string NombreZona { get; set; }

        public string Marca { get; set; }
        public string Modelo { get; set; }

        public DateTime? FechaAdquision { get; set; }

        public string Codigo { get; set; }

        public bool Estado { get; set; }
    }
}

