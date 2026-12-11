using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public class FiltroCatalogoDto
    {
        public string Busqueda { get; set; }
        public string Juego { get; set; }
        public Rareza? Rareza { get; set; }
        public int? PrecioMin { get; set; }
        public int? PrecioMax { get; set; }
        public bool SoloTerminanEn24h { get; set; }
        public string Orden { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 9;
    }
}
