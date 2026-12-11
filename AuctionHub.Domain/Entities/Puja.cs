using System;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;

namespace AuctionHub.Domain.Entities
{
    public class Puja : BaseEntity
    {
        public int IdSubasta { get; set; }

        [Required]
        [StringLength(128)]
        public string IdPostor { get; set; }

        public int Monto { get; set; }
        public DateTime FechaUtc { get; set; }
        public bool EsGanadora { get; set; }

        public Subasta Subasta { get; set; }
    }
}