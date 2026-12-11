using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Web.ViewModels.Items
{
    public class ItemFormViewModel
    {
        public int IdItem { get; set; }

        [Required(ErrorMessage = "El nombre del ítem es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Nombre del ítem")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un juego.")]
        [Display(Name = "Juego")]
        public int? IdJuego { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la rareza.")]
        [Display(Name = "Rareza")]
        public Rareza? Rareza { get; set; }

        [Display(Name = "Descripción")]
        [StringLength(500)]
        public string Descripcion { get; set; }

        [Display(Name = "Atributos del ítem")]
        public List<AtributoItemFormViewModel> Atributos { get; set; }
            = new List<AtributoItemFormViewModel>();

        [Display(Name = "Imagen del ítem")]
        public HttpPostedFileBase ImagenArchivo { get; set; }

        public string ImagenRutaActual { get; set; }

        public IEnumerable<SelectListItem> JuegosDisponibles { get; set; }

        public IEnumerable<SelectListItem> RarezasDisponibles { get; set; }
    }

    public class AtributoItemFormViewModel
    {
        [StringLength(50)]
        [Display(Name = "Atributo")]
        public string Clave { get; set; }

        [StringLength(200)]
        [Display(Name = "Valor")]
        public string Valor { get; set; }
    }
}