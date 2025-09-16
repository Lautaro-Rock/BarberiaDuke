using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModels
{
    public class PagoDTO
    {
            public string Barbero { get; set; }
            public string Cliente { get; set; }
            public string Servicio { get; set; }
            public decimal Precio { get; set; }
            public DateTime Fecha { get; set; }
            public DateTime FechaFin { get; set; }
            public string MetodoPago { get; set; }
            public decimal Acumulado { get; set; }
    }
}
