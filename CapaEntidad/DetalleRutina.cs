using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class DetalleRutina
    {
        public int DetalleRutinaID { get; set; }
        public int RutinaID { get; set; }
        public string DiaSemana { get; set; }
        public string NombreEjercicio { get; set; }
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Descanso { get; set; }
        public int OrdenEjercicio { get; set; }
    }
}
