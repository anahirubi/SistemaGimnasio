using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Rutina
    {
        public int RutinaID { get; set; }
        public int AsignacionEntrenadorID { get; set; }
        public int? EvaluacionFisicaID { get; set; }
        public string NombreRutina { get; set; }
        public string Objetivo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool Estado { get; set; }
    }
}