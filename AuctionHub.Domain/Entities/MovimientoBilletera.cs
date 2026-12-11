using System;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Domain.Entities
{
    public class MovimientoBilletera : BaseEntity
    {
        public int IdBilletera { get; set; }
        public TipoMovimiento Tipo { get; set; }
        public int Monto { get; set; }
        public int SaldoDisponibleResultante { get; set; }
        public int SaldoRetenidoResultante { get; set; }
        public int? IdSubasta { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; }

        public DateTime FechaUtc { get; set; }

        public Billetera Billetera { get; set; }
    }
}