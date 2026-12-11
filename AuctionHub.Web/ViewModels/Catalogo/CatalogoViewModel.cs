using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuctionHub.Web.ViewModels.Catalogo
{
    public class CatalogoViewModel
    {
        public CatalogoFiltrosViewModel Filtros { get; set; }
            = new CatalogoFiltrosViewModel();

        public List<SubastaCardViewModel> Resultados { get; set; }
            = new List<SubastaCardViewModel>();

        public int PaginaActual { get; set; } = 1;

        public int TotalPaginas { get; set; } = 1;

        public int TotalRegistros { get; set; }

        public string OrdenSeleccionado { get; set; }
            = "Más recientes";
    }
}