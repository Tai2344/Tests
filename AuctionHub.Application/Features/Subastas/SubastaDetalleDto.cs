using System;
using System.Collections.Generic;
using AuctionHub.Application.Features.Pujas;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public class SubastaDetalleDto
    {        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public Rareza Rareza { get; set; }
        public string ImagenRuta { get; set; }
        public string Descripcion { get; set; }

        public string IdVendedor { get; set; }
        public string VendedorAlias { get; set; }
        public string AliasLider { get; set; }

        public int PrecioBase { get; set; }
        public int PrecioActual { get; set; }
        public int IncrementoMinimo { get; set; }
        public int PujaMinima { get; set; }
        public int CantidadPujas { get; set; }

        public DateTime FechaCierreUtc { get; set; }
        public EstadoSubasta Estado { get; set; }
        public string MotivoBloqueo { get; set; }

        public int SaldoDisponible { get; set; }

        public bool EsLider { get; set; }
        public bool ParticipoEnLaSubasta { get; set; }
        public bool GanoLaSubasta { get; set; }
        public bool PerdioLaSubasta { get; set; }

        public List<AtributoDetalleDto> Atributos { get; set; } = new List<AtributoDetalleDto>();
        public List<PujaDto> Historial { get; set; } = new List<PujaDto>();

        // El precio de reserva NUNCA va aca
    }

    public class AtributoDetalleDto
    {
        public string Clave { get; set; }
        public string Valor { get; set; }
    }
}