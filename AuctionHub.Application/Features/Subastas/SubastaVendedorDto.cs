using System;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public class SubastaVendedorDto
    {
        public int Id { get; set; }
        public int IdItem { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public Rareza Rareza { get; set; }
        public EstadoSubasta Estado { get; set; }
        public int PrecioBase { get; set; }
        public int? PrecioReserva { get; set; }
        public int IncrementoMinimo { get; set; }
        public int? PrecioActual { get; set; }
        public int CantidadPujas { get; set; }
        public DateTime? FechaInicioUtc { get; set; }
        public DateTime FechaCierreUtc { get; set; }
        public string MotivoBloqueo { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeEliminar { get; set; }
        public bool PuedePublicar { get; set; }
        public bool PuedeCancelar { get; set; }
    }
}
