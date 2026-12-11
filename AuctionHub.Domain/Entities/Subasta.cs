using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Domain.Entities
{
    public class Subasta : BaseEntity
    {
        public int IdItem { get; set; }

        [Required]
        [StringLength(128)]
        public string IdVendedor { get; set; }

        public int PrecioBase { get; set; }
        public int? PrecioReserva { get; set; }
        public int IncrementoMinimo { get; set; }
        public int? PrecioActual { get; set; }

        [StringLength(128)]
        public string IdGanadorActual { get; set; }

        public DateTime? FechaInicioUtc { get; set; }
        public DateTime FechaCierreUtc { get; set; }
        public EstadoSubasta Estado { get; set; }

        [StringLength(200)]
        public string MotivoBloqueo { get; set; }

        [StringLength(128)]
        public string IdAdminBloqueo { get; set; }

        public DateTime? FechaBloqueoUtc { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public Item Item { get; set; }
        public ICollection<Puja> Pujas { get; set; } = new HashSet<Puja>();
    }
}