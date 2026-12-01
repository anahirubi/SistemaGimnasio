using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class EvaluacionFisica
    {
        public int EvaluacionFisicaID { get; set; }
        public int AsignacionEntrenadorID { get; set; }
        public DateTime FechaEvaluacion { get; set; }
        public decimal Peso { get; set; }
        public decimal Estatura { get; set; }
        public decimal? IMC { get; set; }
        public decimal PorcentajeGrasa { get; set; }
        public string Observaciones { get; set; }
    }
}