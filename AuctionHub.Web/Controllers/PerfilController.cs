using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Web.ViewModels.Perfil;
using AuctionHub.Domain.Enums;
using AuctionHub.Domain.Entities;
using AuctionHub.Web.Filters;

namespace AuctionHub.Web.Controllers
{
    [Authorize]
    [UsuarioActivo]
    public class PerfilController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            var idUsuario = User.Identity.GetUserId();

            using (var db = new AuctionHubContext())
            {
                var usuario = db.Users.SingleOrDefault(u => u.Id == idUsuario);
                if (usuario == null) return HttpNotFound();

                var solicitud = db.SolicitudesVendedor
                    .Where(s => s.IdUsuario == usuario.Id)
                    .OrderByDescending(s => s.FechaSolicitudUtc)
                    .FirstOrDefault();

                var model = new PerfilViewModel
                {
                    Alias = usuario.Alias,
                    Correo = usuario.Email,
                    Documento = usuario.Documento,
                    FechaRegistroUtc = usuario.FechaRegistroUtc,
                    EsVendedor = User.IsInRole("Vendedor"),
                    EsAdministrador = User.IsInRole("Administrador"),
                    EstadoSolicitud = solicitud == null ? "Sin solicitud" : solicitud.Estado.ToString(),
                    MotivoRechazo = solicitud == null ? null : solicitud.MotivoRechazo
                };

                return View(model);
            }
        }

        [HttpGet]
        public ActionResult SolicitarVendedor()
        {
            if (!User.IsInRole("Comprador") || User.IsInRole("Vendedor"))
                return RedirectToAction("Index");

            return View("~/Views/Vendedor/SolicitarVendedor.cshtml",
                new SolicitudVendedorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SolicitarVendedor(SolicitudVendedorViewModel model)
        {
            if (!User.IsInRole("Comprador") || User.IsInRole("Vendedor"))
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View("~/Views/Vendedor/SolicitarVendedor.cshtml", model);

            using (var db = new AuctionHubContext())
            {
                var usuario = db.Users.Single(u => u.Alias == User.Identity.Name);

                bool tienePendiente = db.SolicitudesVendedor.Any(s =>
                    s.IdUsuario == usuario.Id && s.Estado == EstadoSolicitud.Pendiente);

                if (tienePendiente)
                {
                    ModelState.AddModelError("",
                        "Ya tienes una solicitud pendiente. Espera a que un administrador la revise.");
                    return View("~/Views/Vendedor/SolicitarVendedor.cshtml", model);
                }


                usuario.NombreCompleto = model.NombreCompleto.Trim();
                usuario.Documento = model.Documento.Trim();

                db.SolicitudesVendedor.Add(new SolicitudVendedor
                {
                    IdUsuario = usuario.Id,
                    Estado = EstadoSolicitud.Pendiente,
                    MotivoSolicitud = model.Motivo.Trim(),
                    FechaSolicitudUtc = DateTime.UtcNow
                });

                db.SaveChanges();
            }

            TempData["Exito"] = "Tu solicitud fue enviada. Un administrador la revisará pronto.";
            return RedirectToAction("Index");
        }
    }
}