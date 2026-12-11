using System.Collections.Generic;

namespace AuctionHub.Application.Features.Subastas
{
    public class ResultadoCatalogoDto
    {
        public List<SubastaResumenDto> Subastas { get; set; } = new List<SubastaResumenDto>();
        public List<string> JuegosDisponibles { get; set; } = new List<string>();
        public int PaginaActual { get; set; } = 1;
        public int TotalPaginas { get; set; } = 1;
        public int TotalRegistros { get; set; }
    }
}
