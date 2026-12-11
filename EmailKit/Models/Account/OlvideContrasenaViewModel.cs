using System.ComponentModel.DataAnnotations;

namespace TuProyecto.Models.Account
{
    public class OlvideContrasenaViewModel
    {
        [Required, EmailAddress]
        [Display(Name = "Correo electrónico")]
        public string Correo 
        {
            get; set; 
        }
    }
}