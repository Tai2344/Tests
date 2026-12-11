using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AuctionHub.Web.ViewModels.Account
{
    public class RestablecerContrasenaViewModel
    {
        [Required] public string UserId { get; set; }
        [Required] public string Codigo { get; set; }

        [Required, DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string Contrasena { get; set; }

        [Required, DataType(DataType.Password)]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarContrasena { get; set; }
    }
}