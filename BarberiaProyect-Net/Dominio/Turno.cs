using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Turno
    {
        public int idTurno { get; set; }
        public int IdBarbero  { get; set; }
        public int IdTipoCorte { get; set; }
        public Servicio Servicio { get; set; } 
        public int idCliente { get; set; }
        public bool Estado { get; set; }    
        public DateTime Fecha { get; set; }
        public decimal PrecioFinal { get; set; }
        public  string NombreBarbero { get; set; }
        public string NombreCliente { get; set; }
  


    }
}
