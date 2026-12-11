using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Features.Pujas
{
    public class EstadoEnVivoDto
    {
        // PERSONA B: solo agregar campos; no renombrar ni quitar (los usan Detalle y la API).
        public int IdSubasta { get; set; }
        public string Estado { get; set; }          // (nombre de los enum sin tilde)
        public int PrecioActual { get; set; }       // el precio base mientras no haya pujas
        public int PujaMinima { get; set; }
        public string AliasLider { get; set; }      // null si no hay pujas
        public int CantidadPujas { get; set; }
        public DateTime FechaCierreUtc { get; set; }
        public List<PujaDto> Historial { get; set; } = new List<PujaDto>();

        // El precio de reserva NUNCA va aquí.
    }
}
