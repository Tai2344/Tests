using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;

namespace AuctionHub.Domain.Entities
{
    public class Juego : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public bool Activo { get; set; }

        public ICollection<Item> Items { get; set; } = new HashSet<Item>();
    }
}