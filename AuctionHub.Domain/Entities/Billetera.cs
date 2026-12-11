using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;

namespace AuctionHub.Domain.Entities
{
    public class Billetera : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string IdUsuario { get; set; }

        public int SaldoDisponible { get; set; }
        public int SaldoRetenido { get; set; }
        public DateTime? UltimaRecompensaUtc { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public int SaldoTotal => SaldoDisponible + SaldoRetenido;

        public ICollection<MovimientoBilletera> Movimientos { get; set; } = new HashSet<MovimientoBilletera>();
    }
}