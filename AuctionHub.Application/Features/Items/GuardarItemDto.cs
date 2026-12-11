using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AuctionHub.Application.Features.Items
{
    public class GuardarItemDto
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        public int IdJuego { get; set; }

        [Required]
        public int Rareza { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        [StringLength(260)]
        public string ImagenRuta { get; set; }

        public List<AtributoItemDto> Atributos { get; set; }
            = new List<AtributoItemDto>();
    }
}