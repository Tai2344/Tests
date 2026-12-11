using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Features.Items
{
    public class ItemDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public int IdJuego { get; set; }

        public string JuegoNombre { get; set; }

        public int Rareza { get; set; }

        public string RarezaNombre { get; set; }

        public string Descripcion { get; set; }

        public string ImagenRuta { get; set; }

        public string Estado { get; set; }

        public DateTime FechaCreacionUtc { get; set; }

        public bool PuedeEditar { get; set; }

        public bool PuedeEliminar { get; set; }

        public List<AtributoItemDto> Atributos { get; set; }
            = new List<AtributoItemDto>();
    }

    public class AtributoItemDto
    {
        public string Clave { get; set; }

        public string Valor { get; set; }
    }
}