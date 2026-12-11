using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Features.Pujas
{
    public class PujaDto
    {
        // PERSONA B: solo agregar campos; no renombrar ni quitar (los usan Detalle y la API).
        public string Alias { get; set; }
        public int Monto { get; set; }
        public DateTime FechaUtc { get; set; }
        public bool EsGanadora { get; set; }

    }
}
