using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace AuctionHub.Web.ViewModels.Billetera
{
    public class RecargaViewModel : IValidatableObject
    {
        [Display(Name = "Cantidad de monedas")]
        [Required(ErrorMessage = "Ingresa el monto de la recarga.")]
        public int? Monto { get; set; }

        public int Minimo =>
            int.Parse(ConfigurationManager.AppSettings["Recarga:Minimo"]);

        public int Maximo =>
            int.Parse(ConfigurationManager.AppSettings["Recarga:Maximo"]);

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Monto.HasValue
                && (Monto.Value < Minimo || Monto.Value > Maximo))
            {
                yield return new ValidationResult(
                    string.Format(
                        "Ingresa entre {0:N0} y {1:N0} monedas.",
                        Minimo,
                        Maximo),
                    new[] { nameof(Monto) });
            }
        }
    }
}