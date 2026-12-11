using System;
using System.ComponentModel.DataAnnotations;
using AuctionHub.Web.Helpers;

namespace AuctionHub.Web.ViewModels.Subasta
{
    public class SubastaFormViewModel
    {
        public int IdSubasta { get; set; }

        [Required]
        public int IdItem { get; set; }

        [Display(Name = "Ítem")]
        public string NombreItem { get; set; }

        [Required(ErrorMessage = "El precio base es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El precio base debe ser mayor a cero.")]
        [Display(Name = "Precio base (monedas)")]
        public int? PrecioBase { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El precio de reserva debe ser mayor a cero.")]
        [MayorOIgualQue("PrecioBase", ErrorMessage = "El precio de reserva debe ser mayor o igual al precio base.")]
        [Display(Name = "Precio de reserva (monedas, opcional)")]
        public int? PrecioReserva { get; set; }

        [Required(ErrorMessage = "El incremento mínimo es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El incremento mínimo debe ser mayor a cero.")]
        [Display(Name = "Incremento mínimo (monedas)")]
        public int? IncrementoMinimo { get; set; }

        [Required(ErrorMessage = "La fecha y hora de cierre son obligatorias.")]
        [Display(Name = "Fecha y hora de cierre (hora de Costa Rica)")]
        [DataType(DataType.DateTime)]
        public DateTime FechaCierreLocal { get; set; }
    }
}