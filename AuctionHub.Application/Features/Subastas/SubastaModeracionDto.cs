using System;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public class SubastaModeracionDto
    {
        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public Rareza Rareza { get; set; }
        public string VendedorAlias { get; set; }
        public string LiderAlias { get; set; }          // null si no hay líder
        public int PrecioActual { get; set; }           // el precio base si no hay pujas
        public int CantidadPujas { get; set; }
        public DateTime FechaCierreUtc { get; set; }
        public EstadoSubasta Estado { get; set; }
        public string MotivoBloqueo { get; set; }
        public string AdminBloqueoAlias { get; set; }
        public DateTime? FechaBloqueoUtc { get; set; }
    }
}