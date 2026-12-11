using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AuctionHub.Web.ViewModels.Items
{
    public class ItemViewModel
    {
        public int IdItem { get; set; }

        [Display(Name = "Nombre del ítem")]
        public string Nombre { get; set; }

        [Display(Name = "Juego")]
        public string JuegoNombre { get; set; }

        [Display(Name = "Rareza")]
        public string Rareza { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Display(Name = "Imagen")]
        public string ImagenRuta { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        public bool PuedeEditar { get; set; }

        public bool PuedeEliminar { get; set; }

        public DateTime FechaCreacionUtc { get; set; }

        public List<AtributoItemResumenViewModel> Atributos { get; set; }
            = new List<AtributoItemResumenViewModel>();
    }

    public class AtributoItemResumenViewModel
    {
        public string Clave { get; set; }

        public string Valor { get; set; }
    }
}