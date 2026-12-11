using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using AuctionHub.Application.Contratos;
using AuctionHub.Domain.Enums;
using AuctionHub.Web.Filters;
using AuctionHub.Web.Helpers;
using AuctionHub.Web.ViewModels.Vendedor;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Controllers
{
    [Autorizar(Roles = "Vendedor")]
    public class VendedorController : Controller
    {
        private static readonly CultureInfo CulturaEs = CultureInfo.GetCultureInfo("es-CR");

        private readonly ISubastaService _subastaService;
        private readonly ICierreService _cierreService;

        public VendedorController(ISubastaService subastaService, ICierreService cierreService)
        {
            _subastaService = subastaService;
            _cierreService = cierreService;
        }

        public ActionResult MisSubastas(string estado)
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            var estadoFiltro = ParsearEstado(estado);
            var subastasDto = _subastaService.ObtenerMisSubastas(idUsuario, estadoFiltro);

            var subastas = subastasDto.Select(s => new MisSubastaItemViewModel
            {
                Id = s.Id,
                NombreItem = s.NombreItem,
                NombreJuego = s.NombreJuego,
                Rareza = FormatearRareza(s.Rareza),
                Estado = FormatearEstado(s.Estado),
                PrecioBase = s.PrecioBase,
                PrecioActual = s.PrecioActual ?? 0,
                CantidadPujas = s.CantidadPujas,
                FechaCierreTexto = FormatearFechaCierre(s.Estado, s.FechaCierreUtc),
                MotivoBloqueo = s.MotivoBloqueo,
                PuedeEditar = s.PuedeEditar,
                PuedeEliminar = s.PuedeEliminar,
                PuedePublicar = s.PuedePublicar,
                PuedeCancelar = s.PuedeCancelar
            }).ToList();

            var model = new MisSubastasViewModel
            {
                Subastas = subastas,
                EstadoSeleccionado = estadoFiltro.HasValue ? FormatearEstado(estadoFiltro.Value) : null,
                Estados = new List<string>
                {
                    "Borrador",
                    "Activa",
                    "En cierre",
                    "Adjudicada",
                    "Desierta",
                    "Cancelada",
                    "Bloqueada"
                }
            };

            return View(model);
        }

        public ActionResult MisVentas()
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            var ventasDto = _subastaService.ObtenerMisVentas(idUsuario);

            var ventas = ventasDto.Select(v => new VentaItemViewModel
            {
                IdSubasta = v.IdSubasta,
                NombreItem = v.NombreItem,
                NombreJuego = v.NombreJuego,
                Rareza = FormatearRareza(v.Rareza),
                CompradorAlias = v.CompradorAlias,
                FechaTexto = FechaHelper.AHoraLocal(v.FechaUtc).ToString("dd MMM yyyy, HH:mm", CulturaEs),
                PrecioFinal = v.PrecioFinal,
                Comision = v.Comision,
                MontoNeto = v.MontoNeto
            }).ToList();

            var model = new MisVentasViewModel
            {
                Ventas = ventas,
                TotalComisiones = ventas.Sum(v => v.Comision),
                TotalNeto = ventas.Sum(v => v.MontoNeto)
            };

            return View(model);
        }

        private static EstadoSubasta? ParsearEstado(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return null;
            }

            switch (estado.Trim().ToLowerInvariant())
            {
                case "borrador": return EstadoSubasta.Borrador;
                case "activa": return EstadoSubasta.Activa;
                case "en cierre":
                case "encierre": return EstadoSubasta.EnCierre;
                case "adjudicada": return EstadoSubasta.Adjudicada;
                case "desierta": return EstadoSubasta.Desierta;
                case "cancelada": return EstadoSubasta.Cancelada;
                case "bloqueada": return EstadoSubasta.Bloqueada;
                default: return null;
            }
        }

        private static string FormatearEstado(EstadoSubasta estado)
        {
            switch (estado)
            {
                case EstadoSubasta.Borrador: return "Borrador";
                case EstadoSubasta.Activa: return "Activa";
                case EstadoSubasta.EnCierre: return "En cierre";
                case EstadoSubasta.Adjudicada: return "Adjudicada";
                case EstadoSubasta.Desierta: return "Desierta";
                case EstadoSubasta.Cancelada: return "Cancelada";
                case EstadoSubasta.Bloqueada: return "Bloqueada";
                default: return estado.ToString();
            }
        }

        private static string FormatearRareza(Rareza rareza)
        {
            switch (rareza)
            {
                case Rareza.Comun: return "Común";
                case Rareza.Rara: return "Rara";
                case Rareza.Epica: return "Épica";
                case Rareza.Legendaria: return "Legendaria";
                default: return "Común";
            }
        }

        private static string FormatearFechaCierre(EstadoSubasta estado, DateTime fechaCierreUtc)
        {
            if (estado == EstadoSubasta.EnCierre)
            {
                return "Cerrando…";
            }

            return FechaHelper.AHoraLocal(fechaCierreUtc).ToString("dd MMM yyyy, HH:mm", CulturaEs);
        }
    }
}