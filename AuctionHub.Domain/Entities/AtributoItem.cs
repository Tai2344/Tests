using System.ComponentModel.DataAnnotations;
using AuctionHub.Domain.Common;

namespace AuctionHub.Domain.Entities
{
    public class AtributoItem : BaseEntity
    {
        public int IdItem { get; set; }

        [Required]
        [StringLength(50)]
        public string Clave { get; set; }

        [Required]
        [StringLength(200)]
        public string Valor { get; set; }

        public Item Item { get; set; }
    }
}