using System;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public class VentaDto
    {
        public int IdVenta { get; set; }
        public int IdSubasta { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public Rareza Rareza { get; set; }
        public string CompradorAlias { get; set; }
        public DateTime FechaUtc { get; set; }
        public int PrecioFinal { get; set; }
        public int Comision { get; set; }
        public int MontoNeto { get; set; }
    }
}
