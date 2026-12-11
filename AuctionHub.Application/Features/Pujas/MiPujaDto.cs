using System;

namespace AuctionHub.Application.Features.Pujas
{
    public class MiPujaDto
    {
        public int IdSubasta { get; set; }
        public string NombreItem { get; set; }
        public int MiMonto { get; set; }            // mi puja más alta en esa subasta
        public int PrecioActual { get; set; }
        public DateTime FechaCierreUtc { get; set; }
        public string Estado { get; set; }          // Liderando, Superado, Ganada, Perdida
    }
}