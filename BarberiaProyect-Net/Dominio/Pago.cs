using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Pago
    {
        public int idTurno { get; set; }
        public string MetodoPago { get; set; }
        public DateTime Fecha { get; set; }
    }
}
