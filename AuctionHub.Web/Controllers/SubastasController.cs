using System;
using System.Web.Mvc;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Web.Filters;
using AuctionHub.Web.Helpers;
using AuctionHub.Web.ViewModels.Subasta;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Controllers
{
    [Autorizar(Roles = "Vendedor")]
    [UsuarioActivo]
    [Route("Vendedor/Subastas/{action}/{id?}")]
    public class SubastasController : Controller
    {
        private readonly ISubastaService _subastaService;
        private readonly ICierreService _cierreService;

        public SubastasController(ISubastaService subastaService, ICierreService cierreService)
        {
            _subastaService = subastaService;
            _cierreService = cierreService;
        }

        // GET: Vendedor/Subastas/Crear?itemId=5
        public ActionResult Crear(int? itemId)
        {
            _cierreService.CerrarVencidas();

            if (!itemId.HasValue)
            {
                TempData["Error"] = "Debe seleccionar un ítem para crear una subasta.";
                return RedirectToAction("Index", "Items");
            }

            var idUsuario = User.Identity.GetUserId();
            var itemResultado = _subastaService.ObtenerNombreItemParaSubastar(itemId.Value, idUsuario);
            if (!itemResultado.Exito)
            {
                TempData["Error"] = itemResultado.Mensaje;
                return RedirectToAction("Index", "Items");
            }

            var cierrePorDefecto = TruncarAMinutos(FechaHelper.AHoraLocal(DateTime.UtcNow.AddDays(1)));

            var modelo = new SubastaFormViewModel
            {
                IdItem = itemId.Value,
                NombreItem = itemResultado.Datos,
                FechaCierreLocal = cierrePorDefecto
            };

            return View("Crear", modelo);
        }

        // POST: Vendedor/Subastas/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(SubastaFormViewModel modelo, string accion)
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            DateTime fechaCierreUtc = DateTime.MinValue;

            if (modelo.FechaCierreLocal != default(DateTime))
            {
                fechaCierreUtc = FechaHelper.AUtc(modelo.FechaCierreLocal);
                var errorFecha = ReglasSubasta.ValidarFechaCierre(fechaCierreUtc, DateTime.UtcNow);
                if (errorFecha != null)
                {
                    ModelState.AddModelError("FechaCierreLocal", errorFecha);
                }
            }

            if (!ModelState.IsValid)
            {
                CargarNombreItemSiFalta(modelo, idUsuario);
                return View("Crear", modelo);
            }

            var dto = new GuardarSubastaDto
            {
                IdItem = modelo.IdItem,
                PrecioBase = modelo.PrecioBase.Value,
                PrecioReserva = modelo.PrecioReserva,
                IncrementoMinimo = modelo.IncrementoMinimo.Value,
                FechaCierreUtc = fechaCierreUtc
            };

            var esBorrador = string.Equals(accion, "borrador", StringComparison.OrdinalIgnoreCase);
            var resultado = esBorrador
                ? _subastaService.GuardarBorrador(dto, idUsuario)
                : _subastaService.CrearYPublicar(dto, idUsuario);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                CargarNombreItemSiFalta(modelo, idUsuario);
                return View("Crear", modelo);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction("MisSubastas", "Vendedor");
        }

        // GET: Vendedor/Subastas/Editar/5
        public ActionResult Editar(int? id)
        {
            _cierreService.CerrarVencidas();

            if (!id.HasValue)
            {
                TempData["Error"] = "Debe especificar una subasta válida para editar.";
                return RedirectToAction("MisSubastas", "Vendedor");
            }

            var idUsuario = User.Identity.GetUserId();
            var resultado = _subastaService.ObtenerParaEditar(id.Value, idUsuario);
            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction("MisSubastas", "Vendedor");
            }

            var subasta = resultado.Datos;
            var modelo = new SubastaFormViewModel
            {
                IdSubasta = subasta.Id,
                IdItem = subasta.IdItem,
                NombreItem = subasta.NombreItem,
                PrecioBase = subasta.PrecioBase,
                PrecioReserva = subasta.PrecioReserva,
                IncrementoMinimo = subasta.IncrementoMinimo,
                FechaCierreLocal = TruncarAMinutos(FechaHelper.AHoraLocal(subasta.FechaCierreUtc))
            };

            return View("Editar", modelo);
        }

        // POST: Vendedor/Subastas/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(SubastaFormViewModel modelo, string accion)
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            DateTime fechaCierreUtc = DateTime.MinValue;

            if (modelo.FechaCierreLocal != default(DateTime))
            {
                fechaCierreUtc = FechaHelper.AUtc(modelo.FechaCierreLocal);
                var errorFecha = ReglasSubasta.ValidarFechaCierre(fechaCierreUtc, DateTime.UtcNow);
                if (errorFecha != null)
                {
                    ModelState.AddModelError("FechaCierreLocal", errorFecha);
                }
            }

            if (!ModelState.IsValid)
            {
                CargarNombreItemParaEditarSiFalta(modelo, idUsuario);
                return View("Editar", modelo);
            }

            var dto = new GuardarSubastaDto
            {
                IdItem = modelo.IdItem,
                PrecioBase = modelo.PrecioBase.Value,
                PrecioReserva = modelo.PrecioReserva,
                IncrementoMinimo = modelo.IncrementoMinimo.Value,
                FechaCierreUtc = fechaCierreUtc
            };

            var publicar = string.Equals(accion, "publicar", StringComparison.OrdinalIgnoreCase);
            var resultado = _subastaService.EditarBorrador(modelo.IdSubasta, dto, idUsuario, publicar);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                CargarNombreItemParaEditarSiFalta(modelo, idUsuario);
                return View("Editar", modelo);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction("MisSubastas", "Vendedor");
        }

        // POST: Vendedor/Subastas/Publicar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Publicar(int id)
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            var resultado = _subastaService.PublicarBorrador(id, idUsuario);

            TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction("MisSubastas", "Vendedor");
        }

        // POST: Vendedor/Subastas/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id)
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            var resultado = _subastaService.EliminarBorrador(id, idUsuario);

            TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction("MisSubastas", "Vendedor");
        }

        // POST: Vendedor/Subastas/Cancelar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancelar(int id)
        {
            _cierreService.CerrarVencidas();

            var idUsuario = User.Identity.GetUserId();
            var resultado = _subastaService.Cancelar(id, idUsuario);

            TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction("MisSubastas", "Vendedor");
        }

        private void CargarNombreItemSiFalta(SubastaFormViewModel modelo, string idUsuario)
        {
            if (string.IsNullOrWhiteSpace(modelo.NombreItem) && modelo.IdItem > 0)
            {
                var info = _subastaService.ObtenerNombreItemParaSubastar(modelo.IdItem, idUsuario);
                if (info.Exito)
                {
                    modelo.NombreItem = info.Datos;
                }
            }
        }

        private void CargarNombreItemParaEditarSiFalta(SubastaFormViewModel modelo, string idUsuario)
        {
            if (string.IsNullOrWhiteSpace(modelo.NombreItem) && modelo.IdSubasta > 0)
            {
                var info = _subastaService.ObtenerParaEditar(modelo.IdSubasta, idUsuario);
                if (info.Exito)
                {
                    modelo.NombreItem = info.Datos.NombreItem;
                }
            }
        }

        private static DateTime TruncarAMinutos(DateTime fecha)
        {
            return new DateTime(fecha.Year, fecha.Month, fecha.Day, fecha.Hour, fecha.Minute, 0, fecha.Kind);
        }
    }
}