using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AuctionHub.Domain.Enums;
using Microsoft.AspNet.Identity.EntityFramework;

namespace AuctionHub.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(30)]
        [Index("IX_Usuarios_Alias", IsUnique = true)]
        public string Alias { get; set; }

        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [StringLength(20)]
        public string Documento { get; set; }

        public DateTime FechaRegistroUtc { get; set; }

        public EstadoUsuario Estado { get; set; }
    }
}