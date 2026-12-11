using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace AuctionHub.Web.ViewModels.Account
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El alias es obligatorio.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "El alias debe tener entre 3 y 30 caracteres.")]
        [RegularExpression(@"^[A-Za-z0-9_]{3,30}$", ErrorMessage = "El alias solo permite letras sin tilde, números y guion bajo.")]
        [Display(Name = "Alias")]
        public string Alias { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Debe incluir una mayúscula, una minúscula y un número.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; }

        [Required(ErrorMessage = "Confirme la contraseña.")]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarContrasena { get; set; }

        [Display(Name = "Acepto los términos y condiciones")]
        public bool AceptaTerminos { get; set; }

        [Display(Name = "Confirmo que soy mayor de 18 años")]
        public bool EsMayorDe18 { get; set; }
    }
}

