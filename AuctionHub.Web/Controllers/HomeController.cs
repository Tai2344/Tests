using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Enums;
using AuctionHub.Web.ViewModels.Catalogo;
using AuctionHub.Web.ViewModels.Home;
using System;
using System.Linq;
using System.Web.Mvc;

namespace AuctionHub.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICatalogoService _catalogo;
        private readonly ICierreService _cierre;

        public HomeController(ICatalogoService catalogo, ICierreService cierre)
        {
            _catalogo = catalogo;
            _cierre = cierre;
        }
        public ActionResult Index()
        {
            _cierre.CerrarVencidas();

            var resultado = _catalogo.ObtenerCatalogo(new FiltroCatalogoDto
            {
                Orden = "finalizar",
                Pagina = 1,
                TamanoPagina = 3
            });

            var ahoraUtc = DateTime.UtcNow;
            var model = new HomeViewModel
            {
                Destacadas = resultado.Subastas.Select(s => new SubastaCardViewModel
                {
                    Id = s.Id,
                    NombreItem = s.NombreItem,
                    NombreJuego = s.NombreJuego,
                    Rareza = FormatearRarezaHome(s.Rareza),
                    ImagenRuta = s.ImagenRuta,
                    PrecioActual = s.PrecioMostrado,
                    CantidadPujas = s.CantidadPujas,
                    TiempoRestanteTexto = FormatearRestanteHome(s.FechaCierreUtc, ahoraUtc),
                    EstaActiva = true,
                    TerminaEn24h = s.TerminaEn24h
                }).ToList()
            };

            return View(model);
        }

        private static string FormatearRarezaHome(Rareza r)
        {
            switch (r)
            {
                case Rareza.Rara: return "Rara";
                case Rareza.Epica: return "Épica";
                case Rareza.Legendaria: return "Legendaria";
                default: return "Común";
            }
        }

        private static string FormatearRestanteHome(DateTime cierreUtc, DateTime ahoraUtc)
        {
            var r = cierreUtc - ahoraUtc;
            if (r <= TimeSpan.Zero) return "Cerrando…";
            if (r.TotalDays >= 1) return string.Format("{0}d {1}h {2}m", (int)r.TotalDays, r.Hours, r.Minutes);
            if (r.TotalHours >= 1) return string.Format("{0}h {1}m", r.Hours, r.Minutes);
            return r.TotalMinutes >= 1 ? string.Format("{0}m", r.Minutes) : "< 1m";
        }
        public ActionResult Estilos()
        {
            return View();
        }
    }
}