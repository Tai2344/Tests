using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Domain.Entities
{
    public class Item : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public int IdJuego { get; set; }
        public Rareza Rareza { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        [StringLength(260)]
        public string ImagenRuta { get; set; }

        [Required]
        [StringLength(128)]
        public string IdPropietario { get; set; }

        public EstadoItem Estado { get; set; }
        public DateTime FechaCreacionUtc { get; set; }

        public Juego Juego { get; set; }
        public ICollection<AtributoItem> Atributos { get; set; } = new HashSet<AtributoItem>();
        public ICollection<Subasta> Subastas { get; set; } = new HashSet<Subasta>();
    }
}