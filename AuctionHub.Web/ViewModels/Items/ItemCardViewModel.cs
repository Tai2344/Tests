using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuctionHub.Web.ViewModels.Items
{
    public class ItemCardViewModel
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string NombreJuego { get; set; }

        public string Rareza { get; set; }

        public string ImagenRuta { get; set; }

        public string EstadoItem { get; set; }

        public bool MostrarAccionCrearSubasta { get; set; }
    }
}