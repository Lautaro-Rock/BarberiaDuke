using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModels
{
    public class EgresoDTO
    {
        public string Insumo { get; set; }
        public string Marca { get; set; }
        public DateTime? FechaTurno { get; set; }
        public DateTime? FechaTurnoDos { get; set; }
        public decimal Precio { get; set; }
        public decimal Acumulado { get; set; }
    }
}
