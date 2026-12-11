using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuctionHub.Web.ViewModels.Catalogo
{
    public class SubastaCardViewModel
    {
        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public string Rareza { get; set; }
        public string ImagenRuta { get; set; }
        public int PrecioActual { get; set; }
        public int CantidadPujas { get; set; }
        public string TiempoRestanteTexto { get; set; }
        public bool EstaActiva { get; set; } = true;
        public bool TerminaEn24h { get; set; }
    }
}