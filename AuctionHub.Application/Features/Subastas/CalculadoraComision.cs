using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Features.Subastas
{
    public static class CalculadoraComision
    {
        public const int PorcentajeDefecto = 5;

        // Porcentaje del precio final, redondeado hacia arriba, mínimo 1.
        // El porcentaje real sale de Web.config (Comision:Porcentaje); lo lee el servicio, no esta clas
        public static int Calcular(int precioFinal, int porcentaje = PorcentajeDefecto)
        {
            if (precioFinal <= 0)
                throw new ArgumentOutOfRangeException("precioFinal");
            if (porcentaje < 0 || porcentaje > 100)
                throw new ArgumentOutOfRangeException("porcentaje");

            int comision = (int)(((long)precioFinal * porcentaje + 99) / 100);
            return Math.Max(1, comision);
        }

        public static int MontoNeto(int precioFinal, int porcentaje = PorcentajeDefecto)
        {
            return precioFinal - Calcular(precioFinal, porcentaje);
        }

        // PERSONA D
    }
}