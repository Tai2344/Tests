using System.ComponentModel.DataAnnotations;

namespace TuProyecto.Models.Account
{
    public class RestablecerContrasenaViewModel
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public string Codigo { get; set; }

        [Required, DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string Password { get; set; }

        [Required, DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; }
    }
}
