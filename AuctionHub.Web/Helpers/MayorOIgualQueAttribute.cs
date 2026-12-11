using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Web.Mvc;

namespace AuctionHub.Web.Helpers
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class MayorOIgualQueAttribute : ValidationAttribute, IClientValidatable
    {
        private readonly string _propiedadComparada;

        public MayorOIgualQueAttribute(string propiedadComparada)
            : base("El valor debe ser mayor o igual al campo comparado.")
        {
            if (string.IsNullOrWhiteSpace(propiedadComparada))
            {
                throw new ArgumentException("Debe indicar el nombre de la propiedad a comparar.", nameof(propiedadComparada));
            }

            _propiedadComparada = propiedadComparada;
        }

        public string PropiedadComparada => _propiedadComparada;

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var propiedad = validationContext.ObjectType.GetProperty(_propiedadComparada);
            if (propiedad == null)
            {
                return ValidationResult.Success;
            }

            var valorComparado = propiedad.GetValue(validationContext.ObjectInstance, null);
            if (valorComparado == null)
            {
                return ValidationResult.Success;
            }

            decimal actual;
            decimal comparado;
            try
            {
                actual = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                comparado = Convert.ToDecimal(valorComparado, CultureInfo.InvariantCulture);
            }
            catch
            {
                return ValidationResult.Success;
            }

            if (actual < comparado)
            {
                return new ValidationResult(
                    FormatErrorMessage(validationContext.DisplayName),
                    new[] { validationContext.MemberName });
            }

            return ValidationResult.Success;
        }

        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(
            ModelMetadata metadata,
            ControllerContext context)
        {
            var regla = new ModelClientValidationRule
            {
                ErrorMessage = FormatErrorMessage(metadata.GetDisplayName()),
                ValidationType = "mayoroigualque"
            };

            regla.ValidationParameters["otro"] = _propiedadComparada;
            yield return regla;
        }
    }
}