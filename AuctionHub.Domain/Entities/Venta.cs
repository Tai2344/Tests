using System;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;

namespace AuctionHub.Domain.Entities
{
    public class Venta : BaseEntity
    {
        public int IdSubasta { get; set; }

        [Required]
        [StringLength(128)]
        public string IdComprador { get; set; }

        [Required]
        [StringLength(128)]
        public string IdVendedor { get; set; }

        public int PrecioFinal { get; set; }
        public int Comision { get; set; }
        public int MontoNeto { get; set; }
        public DateTime FechaUtc { get; set; }

        public Subasta Subasta { get; set; }
    }
}