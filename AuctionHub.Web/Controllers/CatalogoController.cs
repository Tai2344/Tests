using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Globalization;
using AuctionHub.Web.Helpers;
using Microsoft.AspNet.Identity;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Enums;
using AuctionHub.Web.ViewModels.Catalogo;

namespace AuctionHub.Web.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ICatalogoService _catalogoService;
        private readonly ICierreService _cierreService;

        public CatalogoController(ICatalogoService catalogoService, ICierreService cierreService)
        {
            _catalogoService = catalogoService;
            _cierreService = cierreService;
        }
        private static List<SubastaCardViewModel> ObtenerSeedTemporal()
        {
            return new List<SubastaCardViewModel>
            {
                new SubastaCardViewModel { Id = 1, NombreItem = "Unusual Team Captain", NombreJuego = "Team Fortress 2", Rareza = "Legendaria", PrecioActual = 3500, CantidadPujas = 2, TiempoRestanteTexto = "6d 22h 31m", EstaActiva = true },
                new SubastaCardViewModel { Id = 2, NombreItem = "Vintage Tyrolean", NombreJuego = "Team Fortress 2", Rareza = "Épica", PrecioActual = 6600, CantidadPujas = 4, TiempoRestanteTexto = "3d 23h 31m", EstaActiva = true },
                new SubastaCardViewModel { Id = 3, NombreItem = "Strange Cow Bell", NombreJuego = "Team Fortress 2", Rareza = "Épica", PrecioActual = 2900, CantidadPujas = 3, TiempoRestanteTexto = "4d 0h 31m", EstaActiva = true },
                new SubastaCardViewModel { Id = 4, NombreItem = "Strange Rocket Launcher", NombreJuego = "Team Fortress 2", Rareza = "Rara", PrecioActual = 2500, CantidadPujas = 1, TiempoRestanteTexto = "04 nov, 09:00", EstaActiva = true },
                new SubastaCardViewModel { Id = 5, NombreItem = "Desert Eagle | Firebreathing (Factory New)", NombreJuego = "Counter-Strike 2", Rareza = "Rara", PrecioActual = 7250, CantidadPujas = 6, TiempoRestanteTexto = "06 nov, 12:00", EstaActiva = true },
                new SubastaCardViewModel { Id = 6, NombreItem = "AK-47 | Crane Flight (Factory New)", NombreJuego = "Counter-Strike 2", Rareza = "Épica", PrecioActual = 28000, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = true },
                new SubastaCardViewModel { Id = 7, NombreItem = "Bracers of the Crystalline Queen", NombreJuego = "Dota 2", Rareza = "Común", PrecioActual = 800, CantidadPujas = 0, TiempoRestanteTexto = "10 nov, 06:00", EstaActiva = true },
                new SubastaCardViewModel { Id = 8, NombreItem = "Sawed-Off | Fusion (Factory New)", NombreJuego = "Counter-Strike 2", Rareza = "Común", PrecioActual = 1000, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = true },
                new SubastaCardViewModel { Id = 9, NombreItem = "Dragonclaw Hook", NombreJuego = "Dota 2", Rareza = "Legendaria", PrecioActual = 75000, CantidadPujas = 4, TiempoRestanteTexto = "Finalizada", EstaActiva = false },
                new SubastaCardViewModel { Id = 10, NombreItem = "Unities of Discord - Weapon", NombreJuego = "Dota 2", Rareza = "Épica", PrecioActual = 42000, CantidadPujas = 4, TiempoRestanteTexto = "18 oct, 10:00", EstaActiva = false },
                new SubastaCardViewModel { Id = 11, NombreItem = "AWP | Queen's Gambit (Factory New)", NombreJuego = "Counter-Strike 2", Rareza = "Legendaria", PrecioActual = 0, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = false },
                new SubastaCardViewModel { Id = 12, NombreItem = "Wolfsden Gift", NombreJuego = "Dota 2", Rareza = "Rara", PrecioActual = 0, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = false },
                new SubastaCardViewModel { Id = 13, NombreItem = "Forest Raiders Metal Chest Plate", NombreJuego = "Rust", Rareza = "Rara", PrecioActual = 1800, CantidadPujas = 3, TiempoRestanteTexto = "15h 31m 17s", EstaActiva = true, TerminaEn24h = true },
                new SubastaCardViewModel { Id = 14, NombreItem = "Tempered Roadsign Vest", NombreJuego = "Rust", Rareza = "Común", PrecioActual = 0, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = false },
                new SubastaCardViewModel { Id = 15, NombreItem = "Forest Raiders Roadsign Gloves", NombreJuego = "Rust", Rareza = "Épica", PrecioActual = 0, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = false },
                new SubastaCardViewModel { Id = 16, NombreItem = "Forest Raiders Roadsign Pants", NombreJuego = "Rust", Rareza = "Legendaria", PrecioActual = 0, CantidadPujas = 0, TiempoRestanteTexto = "—", EstaActiva = false }
            };
        }
        public ActionResult Index(string q, string juego, string rareza, int? precioMin, int? precioMax, bool soloTerminanEn24h = false, string orden = "recientes", int pagina = 1)
        {
            _cierreService.CerrarVencidas();

            var filtro = new FiltroCatalogoDto
            {
                Busqueda = q,
                Juego = juego,
                Rareza = ParsearRareza(rareza),
                PrecioMin = precioMin,
                PrecioMax = precioMax,
                SoloTerminanEn24h = soloTerminanEn24h,
                Orden = orden,
                Pagina = pagina,
                TamanoPagina = 9
            };

            var resultado = _catalogoService.ObtenerCatalogo(filtro);
            var ahoraUtc = DateTime.UtcNow;

            var model = new CatalogoViewModel
            {
                Filtros = new CatalogoFiltrosViewModel
                {
                    Busqueda = q,
                    Juegos = resultado.JuegosDisponibles,
                    JuegoSeleccionado = juego,
                    RarezaSeleccionada = rareza,
                    PrecioMin = precioMin,
                    PrecioMax = precioMax,
                    SoloTerminanEn24h = soloTerminanEn24h
                },
                Resultados = resultado.Subastas.Select(s => new SubastaCardViewModel
                {
                    Id = s.Id,
                    NombreItem = s.NombreItem,
                    NombreJuego = s.NombreJuego,
                    Rareza = FormatearRareza(s.Rareza),
                    ImagenRuta = s.ImagenRuta,
                    PrecioActual = s.PrecioMostrado,
                    CantidadPujas = s.CantidadPujas,
                    TiempoRestanteTexto = FormatearTiempoRestante(s.FechaCierreUtc, ahoraUtc),
                    EstaActiva = true,
                    TerminaEn24h = s.TerminaEn24h
                }).ToList(),
                PaginaActual = resultado.PaginaActual,
                TotalPaginas = resultado.TotalPaginas,
                TotalRegistros = resultado.TotalRegistros,
                OrdenSeleccionado = ObtenerTextoOrden(orden)
            };

            return View(model);
        }

        // PERSONA E
        public ActionResult Detalle(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("NoEncontrado", "Error");
            }

            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            var d = _catalogoService.ObtenerDetalle(id.Value, idUsuario);

            if (d == null)
            {
                return RedirectToAction("NoEncontrado", "Error");
            }

            var cultura = new CultureInfo("es-CR");
            var ahoraUtc = DateTime.UtcNow;
            bool autenticado = User.Identity.IsAuthenticated;
            bool esAdmin = User.IsInRole("Administrador");
            bool puedeRol = User.IsInRole("Comprador") || User.IsInRole("Vendedor");
            bool esDuenio = autenticado && d.IdVendedor == idUsuario;
            bool activa = d.Estado == EstadoSubasta.Activa;
            bool vencida = d.FechaCierreUtc <= ahoraUtc;

            var cierreLocal = FechaHelper.AHoraLocal(d.FechaCierreUtc).ToString("dd MMM yyyy, HH:mm", cultura);
            var restante = activa ? FormatearTiempoRestante(d.FechaCierreUtc, ahoraUtc) : "Finalizada";

            var modelo = new SubastaDetalleViewModel
            {
                Id = d.Id,
                NombreItem = d.NombreItem,
                NombreJuego = d.NombreJuego,
                Rareza = FormatearRareza(d.Rareza),
                ImagenRuta = d.ImagenRuta,
                Descripcion = string.IsNullOrWhiteSpace(d.Descripcion)
                    ? "Sin descripción."
                    : d.Descripcion,

                VendedorAlias = d.VendedorAlias,
                InicialVendedor = string.IsNullOrEmpty(d.VendedorAlias)
                    ? "?"
                    : d.VendedorAlias.Substring(0, 1).ToUpperInvariant(),
                LiderAlias = d.AliasLider,

                PrecioBase = d.PrecioBase,
                PrecioActual = d.PrecioActual,
                IncrementoMinimo = d.IncrementoMinimo,
                SiguientePujaMinima = d.PujaMinima,
                CantidadPujas = d.CantidadPujas,

                TiempoRestanteTexto = restante,
                FechaCierreTexto = activa ? cierreLocal + " (" + restante + ")" : cierreLocal,
                EstadoSubasta = d.Estado.ToString(),
                MotivoBloqueo = (esDuenio || esAdmin) ? d.MotivoBloqueo : null,

                SaldoDisponible = d.SaldoDisponible,

                UsuarioAutenticado = autenticado,
                EsVendedorPropietario = esDuenio,
                EstaLiderando = d.EsLider,
                FuiSuperado = activa && d.ParticipoEnLaSubasta && !d.EsLider,
                SubastaCerrada = d.Estado != EstadoSubasta.Borrador && d.Estado != EstadoSubasta.Activa,
                SubastaBloqueada = d.Estado == EstadoSubasta.Bloqueada,
                SubastaDesierta = d.Estado == EstadoSubasta.Desierta,
                GanoLaSubasta = d.GanoLaSubasta,
                PerdioLaSubasta = d.PerdioLaSubasta,

                PuedePujar = autenticado && puedeRol && !esDuenio && activa && !vencida && !d.EsLider,
                PuedeEditar = esDuenio && d.Estado == EstadoSubasta.Borrador,
                PuedeCancelar = esDuenio && ReglasSubasta.PuedeCancelar(d.Estado, d.CantidadPujas, d.FechaCierreUtc, ahoraUtc),
                PuedeActualizar = activa
            };

            modelo.Atributos.Add(new AtributoItemViewModel { Nombre = "Juego", Valor = d.NombreJuego });
            modelo.Atributos.Add(new AtributoItemViewModel { Nombre = "Rareza", Valor = modelo.Rareza });
            foreach (var a in d.Atributos)
            {
                modelo.Atributos.Add(new AtributoItemViewModel { Nombre = a.Clave, Valor = a.Valor });
            }

            foreach (var p in d.Historial)
            {
                modelo.HistorialPujas.Add(new PujaDetalleViewModel
                {
                    UsuarioAlias = p.Alias,
                    Monto = p.Monto,
                    FechaTexto = FechaHelper.AHoraLocal(p.FechaUtc).ToString("dd MMM yyyy, HH:mm", cultura)
                });
            }

            return View(modelo);
        }
        private static string ObtenerTextoOrden(string orden)
        {
            switch (orden)
            {
                case "precio-menor": return "Precio: menor a mayor";
                case "precio-mayor": return "Precio: mayor a menor";
                case "finalizar": return "Por finalizar";
                default: return "Más recientes";
            }
        }
        private static Rareza? ParsearRareza(string rareza)
        {
            if (string.IsNullOrWhiteSpace(rareza))
            {
                return null;
            }

            switch (rareza.Trim().ToLowerInvariant())
            {
                case "común":
                case "comun": return Rareza.Comun;
                case "rara": return Rareza.Rara;
                case "épica":
                case "epica": return Rareza.Epica;
                case "legendaria": return Rareza.Legendaria;
                default: return null;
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

        private static string FormatearTiempoRestante(DateTime fechaCierreUtc, DateTime ahoraUtc)
        {
            var restante = fechaCierreUtc - ahoraUtc;
            if (restante <= TimeSpan.Zero)
            {
                return "Cerrando…";
            }

            if (restante.TotalDays >= 1)
            {
                return string.Format("{0}d {1}h {2}m", (int)restante.TotalDays, restante.Hours, restante.Minutes);
            }

            if (restante.TotalHours >= 1)
            {
                return string.Format("{0}h {1}m", restante.Hours, restante.Minutes);
            }

            if (restante.TotalMinutes >= 1)
            {
                return string.Format("{0}m", restante.Minutes);
            }

            return "< 1m";
        }
    }
}