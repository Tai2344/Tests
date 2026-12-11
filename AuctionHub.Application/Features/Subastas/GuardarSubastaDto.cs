using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Features.Subastas
{
    public class GuardarSubastaDto
    {
        public int IdItem { get; set; }
        public int PrecioBase { get; set; }
        public int? PrecioReserva { get; set; }
        public int IncrementoMinimo { get; set; }
        public DateTime FechaCierreUtc { get; set; }
    }
}
