using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Features.Subastas
{
    public static class ReglasSubasta
    {
        // Eliminar un borrador no es una transición: es un borrado físico.
        // "Cancelar solo sin pujas" y "no vencida" son reglas del servicio, no de esta tabla.
        public static bool PuedeTransicionar(EstadoSubasta desde, EstadoSubasta hacia)
        {
            switch (desde)
            {
                case EstadoSubasta.Borrador:
                    return hacia == EstadoSubasta.Activa;

                case EstadoSubasta.Activa:
                    return hacia == EstadoSubasta.EnCierre
                        || hacia == EstadoSubasta.Cancelada
                        || hacia == EstadoSubasta.Bloqueada;

                case EstadoSubasta.EnCierre:
                    return hacia == EstadoSubasta.Adjudicada
                        || hacia == EstadoSubasta.Desierta;

                default:
                    return false; // Adjudicada, Desierta, Cancelada y Bloqueada son terminales
            }
        }

        public static bool EsTerminal(EstadoSubasta estado)
        {
            return estado == EstadoSubasta.Adjudicada
                || estado == EstadoSubasta.Desierta
                || estado == EstadoSubasta.Cancelada
                || estado == EstadoSubasta.Bloqueada;
        }

        // Vigente = Borrador, Activa o EnCierre
        public static bool EstaVigente(EstadoSubasta estado)
        {
            return !EsTerminal(estado);
        }

        // PERSONA C: agregar aquí las demás reglas de subasta
        public const int MinutosMinimosCierre = 5;
        public const int DiasMaximosCierre = 7;

        public static string ValidarPrecios(int precioBase, int? precioReserva, int incrementoMinimo)
        {
            if (precioBase <= 0)
            {
                return "El precio base debe ser mayor a cero.";
            }

            if (incrementoMinimo <= 0)
            {
                return "El incremento mínimo debe ser mayor a cero.";
            }

            if (precioReserva.HasValue && precioReserva.Value < precioBase)
            {
                return "El precio de reserva debe ser mayor o igual al precio base.";
            }

            return null;
        }

        public static string ValidarFechaCierre(DateTime fechaCierreUtc, DateTime ahoraUtc)
        {
            if (fechaCierreUtc < ahoraUtc.AddMinutes(MinutosMinimosCierre))
            {
                return "La fecha de cierre debe estar al menos 5 minutos en el futuro.";
            }

            if (fechaCierreUtc > ahoraUtc.AddDays(DiasMaximosCierre))
            {
                return "La fecha de cierre no puede superar los 7 días desde este momento.";
            }

            return null;
        }

        public static bool EsFechaCierreValida(DateTime fechaCierreUtc, DateTime ahoraUtc)
        {
            return ValidarFechaCierre(fechaCierreUtc, ahoraUtc) == null;
        }

        public static bool PuedeEditar(EstadoSubasta estado)
        {
            return estado == EstadoSubasta.Borrador;
        }

        public static bool PuedeEliminar(EstadoSubasta estado)
        {
            return estado == EstadoSubasta.Borrador;
        }

        public static bool PuedePublicar(EstadoSubasta estado)
        {
            return PuedeTransicionar(estado, EstadoSubasta.Activa);
        }

        public static bool PuedeCancelar(EstadoSubasta estado, int cantidadPujas, DateTime fechaCierreUtc, DateTime ahoraUtc)
        {
            return PuedeTransicionar(estado, EstadoSubasta.Cancelada)
                && cantidadPujas == 0
                && fechaCierreUtc > ahoraUtc;
        }
    }
}