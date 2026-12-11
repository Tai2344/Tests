using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Web.ViewModels.Administracion;
using AuctionHub.Domain.Enums;
using Microsoft.AspNet.Identity.EntityFramework;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Web.Filters;
using AuctionHub.Web.Helpers;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdministracionController : Controller
    {    
        private static readonly CultureInfo Cultura = new CultureInfo("es-CR");

        private readonly ICierreService _cierre;
        private readonly IModeracionService _moderacion;

        public AdministracionController(ICierreService cierre, IModeracionService moderacion)
        {
            _cierre = cierre;
            _moderacion = moderacion;
        }

        [Authorize(Roles = "Administrador")]
        public ActionResult Solicitudes(string estado)
        {
            using (var db = new AuctionHubContext())
            {
                var query = from s in db.SolicitudesVendedor
                            join u in db.Users on s.IdUsuario equals u.Id
                            select new { s, u };

                if (estado == "Pendiente")
                    query = query.Where(x => x.s.Estado == EstadoSolicitud.Pendiente);
                else if (estado == "Aprobada")
                    query = query.Where(x => x.s.Estado == EstadoSolicitud.Aprobada);
                else if (estado == "Rechazada")
                    query = query.Where(x => x.s.Estado == EstadoSolicitud.Rechazada);
                else
                    estado = null;

                // Pendientes primero y luego las más recientes
                var datos = query
                    .OrderBy(x => x.s.Estado)
                    .ThenByDescending(x => x.s.FechaSolicitudUtc)
                    .Select(x => new
                    {
                        x.s.Id,
                        x.u.Alias,
                        Correo = x.u.Email,
                        x.u.NombreCompleto,
                        x.u.Documento,
                        Motivo = x.s.MotivoSolicitud,
                        FechaSolicitud = x.s.FechaSolicitudUtc,
                        x.s.Estado,
                        x.s.MotivoRechazo,
                        x.s.IdRevisor,
                        x.s.FechaRevisionUtc,
                        Suspendido = x.u.Estado == EstadoUsuario.Suspendido
                    })
                    .ToList();

                var idsRevisor = datos
                    .Where(d => d.IdRevisor != null)
                    .Select(d => d.IdRevisor)
                    .Distinct()
                    .ToList();

                var revisores = db.Users
                    .Where(u => idsRevisor.Contains(u.Id))
                    .ToDictionary(u => u.Id, u => u.Alias);

                var model = new SolicitudesViewModel
                {
                    EstadoSeleccionado = estado,
                    Estados = new List<string> { "Pendiente", "Aprobada", "Rechazada" },
                    Solicitudes = datos.Select(d => new SolicitudItemViewModel
                    {
                        Id = d.Id,
                        Alias = d.Alias,
                        Correo = d.Correo,
                        NombreCompleto = d.NombreCompleto,
                        Documento = d.Documento,
                        Motivo = d.Motivo,
                        FechaSolicitudTexto = FormatearFecha(d.FechaSolicitud),
                        Estado = d.Estado.ToString(),
                        MotivoRechazo = d.MotivoRechazo,
                        RevisorAlias = d.IdRevisor != null && revisores.ContainsKey(d.IdRevisor) ? revisores[d.IdRevisor] : null,
                        FechaRevisionTexto = d.FechaRevisionUtc.HasValue ? FormatearFecha(d.FechaRevisionUtc.Value) : null,
                        UsuarioSuspendido = d.Suspendido
                    }).ToList()
                };

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public ActionResult AprobarSolicitud(int id)
        {
            using (var db = new AuctionHubContext())
            {
                var solicitud = db.SolicitudesVendedor.SingleOrDefault(s => s.Id == id);
                if (solicitud == null)
                {
                    TempData["Error"] = "No se encontró la solicitud.";
                    return RedirectToAction("Solicitudes");
                }

                if (solicitud.Estado != EstadoSolicitud.Pendiente)
                {
                    TempData["Error"] = "Esta solicitud ya fue revisada.";
                    return RedirectToAction("Solicitudes");
                }

                var usuario = db.Users.Include(u => u.Roles).Single(u => u.Id == solicitud.IdUsuario);
                if (usuario.Estado == EstadoUsuario.Suspendido)
                {
                    TempData["Error"] = "No se puede aprobar la solicitud de un usuario suspendido.";
                    return RedirectToAction("Solicitudes");
                }

                var rolVendedor = db.Roles.Single(r => r.Name == "Vendedor");
                var admin = db.Users.Single(u => u.Alias == User.Identity.Name);

                if (!usuario.Roles.Any(r => r.RoleId == rolVendedor.Id))
                    usuario.Roles.Add(new IdentityUserRole { UserId = usuario.Id, RoleId = rolVendedor.Id });

                solicitud.Estado = EstadoSolicitud.Aprobada;
                solicitud.MotivoRechazo = null;
                solicitud.IdRevisor = admin.Id;
                solicitud.FechaRevisionUtc = DateTime.UtcNow;

                db.SaveChanges();

                TempData["Exito"] = "Solicitud aprobada: " + usuario.Alias + " ahora es vendedor.";
            }

            return RedirectToAction("Solicitudes");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public ActionResult RechazarSolicitud(int id, string motivo)
        {
            motivo = (motivo ?? "").Trim();

            if (motivo.Length == 0)
            {
                TempData["Error"] = "Debes indicar el motivo del rechazo.";
                return RedirectToAction("Solicitudes");
            }

            if (motivo.Length > 200)
            {
                TempData["Error"] = "El motivo del rechazo no puede superar los 200 caracteres.";
                return RedirectToAction("Solicitudes");
            }

            using (var db = new AuctionHubContext())
            {
                var solicitud = db.SolicitudesVendedor.SingleOrDefault(s => s.Id == id);
                if (solicitud == null)
                {
                    TempData["Error"] = "No se encontró la solicitud.";
                    return RedirectToAction("Solicitudes");
                }

                if (solicitud.Estado != EstadoSolicitud.Pendiente)
                {
                    TempData["Error"] = "Esta solicitud ya fue revisada.";
                    return RedirectToAction("Solicitudes");
                }

                var admin = db.Users.Single(u => u.Alias == User.Identity.Name);

                solicitud.Estado = EstadoSolicitud.Rechazada;
                solicitud.MotivoRechazo = motivo;
                solicitud.IdRevisor = admin.Id;
                solicitud.FechaRevisionUtc = DateTime.UtcNow;

                db.SaveChanges();

                TempData["Exito"] = "Solicitud rechazada.";
            }

            return RedirectToAction("Solicitudes");
        }

        // Usuarios

        [Authorize(Roles = "Administrador")]
        public ActionResult Usuarios(string q, string estado)
        {
            using (var db = new AuctionHubContext())
            {
                var query = db.Users.AsQueryable();

                if (!string.IsNullOrWhiteSpace(q))
                {
                    var texto = q.Trim();
                    query = query.Where(u => u.Alias.Contains(texto));
                }

                if (estado == "Activo")
                    query = query.Where(u => u.Estado == EstadoUsuario.Activo);
                else if (estado == "Suspendido")
                    query = query.Where(u => u.Estado == EstadoUsuario.Suspendido);
                else
                    estado = null;

                var usuarios = query.Include(u => u.Roles).OrderBy(u => u.Alias).ToList();

                var nombresRol = db.Roles.ToDictionary(r => r.Id, r => r.Name);

                var subastasPorVendedor = db.Subastas
                    .Where(s => s.Estado == EstadoSubasta.Activa || s.Estado == EstadoSubasta.EnCierre)
                    .GroupBy(s => s.IdVendedor)
                    .Select(g => new { Id = g.Key, Total = g.Count() })
                    .ToDictionary(x => x.Id, x => x.Total);

                var pujasPorPostor = db.Pujas
                    .Where(p => p.Subasta.Estado == EstadoSubasta.Activa || p.Subasta.Estado == EstadoSubasta.EnCierre)
                    .GroupBy(p => p.IdPostor)
                    .Select(g => new { Id = g.Key, Total = g.Count() })
                    .ToDictionary(x => x.Id, x => x.Total);

                var model = new UsuariosViewModel
                {
                    Busqueda = q,
                    EstadoSeleccionado = estado,
                    Usuarios = usuarios.Select(u =>
                    {
                        var roles = u.Roles
                            .Where(r => nombresRol.ContainsKey(r.RoleId))
                            .Select(r => nombresRol[r.RoleId])
                            .OrderBy(n => n)
                            .ToList();

                        return new UsuarioItemViewModel
                        {
                            Id = u.Id,
                            Alias = u.Alias,
                            Correo = u.Email,
                            Roles = string.Join(", ", roles),
                            EsAdministrador = roles.Contains("Administrador"),
                            Estado = u.Estado.ToString(),
                            FechaRegistroTexto = u.FechaRegistroUtc.ToLocalTime().ToString("dd MMM yyyy", Cultura),
                            SubastasVigentes = subastasPorVendedor.ContainsKey(u.Id) ? subastasPorVendedor[u.Id] : 0,
                            PujasVigentes = pujasPorPostor.ContainsKey(u.Id) ? pujasPorPostor[u.Id] : 0
                        };
                    }).ToList()
                };

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public ActionResult Suspender(string id)
        {
            return CambiarEstadoUsuario(id, EstadoUsuario.Suspendido);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public ActionResult Reactivar(string id)
        {
            return CambiarEstadoUsuario(id, EstadoUsuario.Activo);
        }

        private ActionResult CambiarEstadoUsuario(string id, EstadoUsuario nuevoEstado)
        {
            using (var db = new AuctionHubContext())
            {
                var usuario = db.Users.Include(u => u.Roles).SingleOrDefault(u => u.Id == id);
                if (usuario == null)
                {
                    TempData["Error"] = "No se encontró el usuario.";
                    return RedirectToAction("Usuarios");
                }

                if (nuevoEstado == EstadoUsuario.Suspendido)
                {
                    var rolAdmin = db.Roles.SingleOrDefault(r => r.Name == "Administrador");

                    if (usuario.Alias == User.Identity.Name ||
                        (rolAdmin != null && usuario.Roles.Any(r => r.RoleId == rolAdmin.Id)))
                    {
                        TempData["Error"] = "No se puede suspender a un administrador.";
                        return RedirectToAction("Usuarios");
                    }
                }

                if (usuario.Estado != nuevoEstado)
                {
                    usuario.Estado = nuevoEstado;

                    usuario.SecurityStamp = Guid.NewGuid().ToString();

                    db.SaveChanges();
                }

                TempData["Exito"] = nuevoEstado == EstadoUsuario.Suspendido
                    ? "Usuario " + usuario.Alias + " suspendido."
                    : "Usuario " + usuario.Alias + " reactivado.";
            }

            return RedirectToAction("Usuarios");
        }

        // Moderación de subastas (Persona D)

        [UsuarioActivo]
        public ActionResult Subastas(string estado)
        {
            _cierre.CerrarVencidas();

            var filtro = ConvertirEstado(estado);
            if (filtro == null)
                estado = null;

            var subastas = _moderacion.ObtenerSubastas(filtro);

            var model = new SubastasModeracionViewModel
            {
                EstadoSeleccionado = estado,
                Estados = new List<string> { "Activa", "En cierre", "Adjudicada", "Desierta", "Cancelada", "Bloqueada" },
                Subastas = subastas.Select(s => new SubastaModeracionItemViewModel
                {
                    Id = s.Id,
                    NombreItem = s.NombreItem,
                    NombreJuego = s.NombreJuego,
                    Rareza = s.Rareza == Rareza.Epica ? "Épica" : s.Rareza.ToString(),
                    VendedorAlias = s.VendedorAlias,
                    LiderAlias = s.LiderAlias ?? "—",
                    PrecioActual = s.PrecioActual,
                    CantidadPujas = s.CantidadPujas,
                    FechaCierreTexto = TextoCierre(s),
                    Estado = NombreEstado(s.Estado),
                    MotivoBloqueo = s.MotivoBloqueo,
                    AdminBloqueoAlias = s.AdminBloqueoAlias,
                    FechaBloqueoTexto = s.FechaBloqueoUtc.HasValue ? FormatearFechaCR(s.FechaBloqueoUtc.Value) : null,
                    PuedeBloquear = s.Estado == EstadoSubasta.Activa
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [UsuarioActivo]
        public ActionResult BloquearSubasta(int id, string motivo, string estado)
        {
            _cierre.CerrarVencidas();

            var resultado = _moderacion.Bloquear(id, motivo, User.Identity.GetUserId());

            if (resultado.Exito)
                TempData["Exito"] = resultado.Mensaje;
            else
                TempData["Error"] = resultado.Mensaje;

            return RedirectToAction("Subastas", new { estado = estado });
        }

        private static EstadoSubasta? ConvertirEstado(string estado)
        {
            switch (estado)
            {
                case "Activa": return EstadoSubasta.Activa;
                case "En cierre": return EstadoSubasta.EnCierre;
                case "Adjudicada": return EstadoSubasta.Adjudicada;
                case "Desierta": return EstadoSubasta.Desierta;
                case "Cancelada": return EstadoSubasta.Cancelada;
                case "Bloqueada": return EstadoSubasta.Bloqueada;
                default: return null;
            }
        }

        private static string NombreEstado(EstadoSubasta estado)
        {
            return estado == EstadoSubasta.EnCierre ? "En cierre" : estado.ToString();
        }

        private static string TextoCierre(SubastaModeracionDto s)
        {
            switch (s.Estado)
            {
                case EstadoSubasta.Activa: return FormatearFechaCR(s.FechaCierreUtc);
                case EstadoSubasta.EnCierre: return "Cerrando…";
                case EstadoSubasta.Adjudicada:
                case EstadoSubasta.Desierta: return "Finalizada";
                default: return "—";
            }
        }

        private static string FormatearFechaCR(DateTime fechaUtc)
        {
            return FechaHelper.AHoraLocal(fechaUtc).ToString("dd MMM, HH:mm", Cultura);
        }

        private static string FormatearFecha(DateTime fechaUtc)
        {
            return fechaUtc.ToLocalTime().ToString("dd MMM, HH:mm", Cultura);
        }
    }
}
