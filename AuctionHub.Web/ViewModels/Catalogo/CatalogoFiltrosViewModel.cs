using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuctionHub.Web.ViewModels.Catalogo
{
    public class CatalogoFiltrosViewModel
    {
        public string Busqueda { get; set; }
        public List<string> Juegos { get; set; } = new List<string>();
        public string JuegoSeleccionado { get; set; }
        public List<string> Rarezas { get; set; } = new List<string> { "Común", "Rara", "Épica", "Legendaria" };
        public string RarezaSeleccionada { get; set; }
        public int? PrecioMin { get; set; }
        public int? PrecioMax { get; set; }
        public bool SoloTerminanEn24h { get; set; }
    }
}