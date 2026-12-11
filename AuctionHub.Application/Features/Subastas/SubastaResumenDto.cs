using System;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public class SubastaResumenDto
    {
        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public Rareza Rareza { get; set; }
        public string ImagenRuta { get; set; }
        public int PrecioBase { get; set; }
        public int? PrecioActual { get; set; }
        public int PrecioMostrado { get; set; }
        public int CantidadPujas { get; set; }
        public DateTime? FechaInicioUtc { get; set; }
        public DateTime FechaCierreUtc { get; set; }
        public bool TerminaEn24h { get; set; }
    }
}
