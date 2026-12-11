using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AuctionHub.Application.Features.Pujas
{
    public static class ReglasPuja
    {
        // Primera puja: el precio base. Siguientes: precio actual + incremento.
        // precioActual es null mientras no haya pujas.
        public static int PujaMinima(int precioBase, int? precioActual, int incrementoMinimo)
        {
            return precioActual.HasValue
                ? precioActual.Value + incrementoMinimo
                : precioBase;
        }

        public static bool EsMontoValido(int monto, int precioBase, int? precioActual, int incrementoMinimo)
        {
            return monto >= PujaMinima(precioBase, precioActual, incrementoMinimo);
        }

        // PERSONA B: agregar aquí las demás reglas de puja
    }
}