using System;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Domain.Entities
{
    public class SolicitudVendedor : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string IdUsuario { get; set; }

        public EstadoSolicitud Estado { get; set; }

        [Required]
        [StringLength(500)]
        public string MotivoSolicitud { get; set; }

        [StringLength(200)]
        public string MotivoRechazo { get; set; }

        public DateTime FechaSolicitudUtc { get; set; }

        [StringLength(128)]
        public string IdRevisor { get; set; }

        public DateTime? FechaRevisionUtc { get; set; }
    }
}