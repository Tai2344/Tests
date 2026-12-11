using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Billeteras;
using AuctionHub.Web.Filters;
using AuctionHub.Web.ViewModels.Billetera;

namespace AuctionHub.Web.Controllers
{
    [Authorize(Roles = "Comprador,Vendedor")]
    public class BilleteraController : Controller
    {
        private readonly IBilleteraService _billeteraService;
        private readonly ICierreService _cierreService;

        public BilleteraController(
            IBilleteraService billeteraService,
            ICierreService cierreService)
        {
            _billeteraService = billeteraService;
            _cierreService = cierreService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            _cierreService.CerrarVencidas();

            var resultado = _billeteraService.Obtener(
                User.Identity.GetUserId());

            if (!resultado.Exito)
                return HttpNotFound();

            return View(CrearModelo(resultado.Datos));
        }

        [HttpGet]
        public ActionResult Recargar()
        {
            _cierreService.CerrarVencidas();

            return View(new RecargaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [UsuarioActivo]
        public ActionResult Recargar(RecargaViewModel model)
        {
            _cierreService.CerrarVencidas();

            if (model == null)
                return new HttpStatusCodeResult(400);

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                Response.TrySkipIisCustomErrors = true;

                return View(model);
            }

            var resultado = _billeteraService.Recargar(
                User.Identity.GetUserId(),
                model.Monto.Value);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje);

                Response.StatusCode = 400;
                Response.TrySkipIisCustomErrors = true;

                return View(model);
            }

            TempData["Exito"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public ActionResult Saldo()
        {
            var resultado = _billeteraService.Obtener(
                User.Identity.GetUserId(),
                incluirMovimientos: false);

            if (!resultado.Exito)
                return HttpNotFound();

            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            return Json(
                new
                {
                    SaldoDisponible = resultado.Datos.SaldoDisponible,
                    SaldoRetenido = resultado.Datos.SaldoRetenido
                },
                JsonRequestBehavior.AllowGet);
        }

        [ChildActionOnly]
        [AllowAnonymous]
        public ActionResult SaldoHeader()
        {
            if (!User.Identity.IsAuthenticated
                || User.IsInRole("Administrador")
                || !(User.IsInRole("Comprador")
                    || User.IsInRole("Vendedor")))
            {
                return Content(string.Empty);
            }

            var resultado = _billeteraService.Obtener(
                User.Identity.GetUserId(),
                incluirMovimientos: false);

            if (!resultado.Exito)
                return Content(string.Empty);

            return PartialView(
                "~/Views/Shared/_SaldoHeader.cshtml",
                CrearModelo(resultado.Datos));
        }

        private static BilleteraViewModel CrearModelo(
            BilleteraDto datos)
        {
            return new BilleteraViewModel
            {
                SaldoDisponible = datos.SaldoDisponible,
                SaldoRetenido = datos.SaldoRetenido,
                SaldoTotal = datos.SaldoTotal,
                Movimientos = datos.Movimientos
                    .Select(m => new MovimientoViewModel
                    {
                        Fecha = AuctionHub.Web.Helpers.FechaHelper.AHoraLocal(m.FechaUtc),
                        Tipo = ObtenerNombreTipo(m.Tipo),
                        Descripcion = m.Descripcion,
                        Monto = EsSalida(m.Tipo)
    ? -m.Monto
    : m.Monto,
                        SaldoDisponibleResultante = m.SaldoDisponibleResultante,
                        SaldoRetenidoResultante = m.SaldoRetenidoResultante
                    })
                    .ToList()
            };
        }

        private static bool EsSalida(string tipo)
        {
            return tipo == "Retencion"
                || tipo == "Pago"
                || tipo == "Comision";
        }

        private static string ObtenerNombreTipo(string tipo)
        {
            switch (tipo)
            {
                case "SaldoInicial":
                    return "Saldo inicial";
                case "RecompensaDiaria":
                    return "Recompensa diaria";
                case "Recarga":
                    return "Recarga";
                case "Retencion":
                    return "Retención";
                case "Liberacion":
                    return "Liberación";
                case "Pago":
                    return "Pago (del retenido)";
                case "Cobro":
                    return "Cobro";
                case "Comision":
                    return "Comisión";
                default:
                    return tipo;
            }
        }
    }
}