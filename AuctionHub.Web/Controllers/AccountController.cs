using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Infrastructure.Identity;
using AuctionHub.Web.ViewModels.Account;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;

namespace AuctionHub.Web.Controllers
{
    public class AccountController : Controller
    {
        private ApplicationUserManager UserManager
        {
            get { return HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
        }

        private ApplicationSignInManager SignInManager
        {
            get { return HttpContext.GetOwinContext().Get<ApplicationSignInManager>(); }
        }

        private AuctionHubContext Db
        {
            get { return HttpContext.GetOwinContext().Get<AuctionHubContext>(); }
        }

        [AllowAnonymous]
        [HttpGet]

        private async Task EnviarCorreoConfirmacionAsync(string userId)
        {
            var token = await UserManager.GenerateEmailConfirmationTokenAsync(userId);
            var url = Url.Action("ConfirmarCorreo", "Account",
                new { userId = userId, codigo = token }, Request.Url.Scheme);

            await UserManager.SendEmailAsync(userId, "Confirme su correo",
                "Para activar su cuenta haga clic <a href=\"" +
                HttpUtility.HtmlAttributeEncode(url) +
                "\">aquí</a>. El vínculo vence en dos horas.");
        }

        private async Task EnviarCorreoRestablecimientoAsync(string userId)
        {
            var token = await UserManager.GeneratePasswordResetTokenAsync(userId);
            var url = Url.Action("RestablecerContrasena", "Account",
                new { userId = userId, codigo = token }, Request.Url.Scheme);

            await UserManager.SendEmailAsync(userId, "Restablecer contraseña",
                "Para elegir una nueva contraseña haga clic <a href=\"" +
                HttpUtility.HtmlAttributeEncode(url) +
                "\">aquí</a>. Si no lo solicitó, ignore este mensaje.");
        }

        private async Task IntentarEnvioCorreoAsync(Func<Task> envio, string operacion)
        {
            try
            {
                await envio();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error enviando correo de {0}: {1}", operacion, ex);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult RevisaTuCorreo()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> ConfirmarCorreo(string userId, string codigo)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(codigo))
                return PaginaNoEncontrada();

            var usuario = await UserManager.FindByIdAsync(userId);
            if (usuario == null)
                return PaginaNoEncontrada();

            var tokenValido = await UserManager.VerifyUserTokenAsync(
                usuario.Id, "EmailConfirmation", codigo);

            if (!tokenValido)
                return PaginaNoEncontrada();

            if (await UserManager.IsEmailConfirmedAsync(usuario.Id))
                return View(true);

            var resultado = await UserManager.ConfirmEmailAsync(usuario.Id, codigo);
            return resultado.Succeeded ? View(true) : PaginaNoEncontrada();
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult ReenviarConfirmacion()
        {
            return View(new CorreoViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ReenviarConfirmacion(CorreoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = await UserManager.FindByEmailAsync(model.Correo.Trim());
            if (usuario != null && !await UserManager.IsEmailConfirmedAsync(usuario.Id))
            {
                await IntentarEnvioCorreoAsync(
                    () => EnviarCorreoConfirmacionAsync(usuario.Id),
                    "reenvío de confirmación");
            }

            return RedirectToAction("RevisaTuCorreo");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult RecuperarContrasena()
        {
            return View(new CorreoViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RecuperarContrasena(CorreoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = await UserManager.FindByEmailAsync(model.Correo.Trim());
            if (usuario != null && await UserManager.IsEmailConfirmedAsync(usuario.Id))
            {
                await IntentarEnvioCorreoAsync(
                    () => EnviarCorreoRestablecimientoAsync(usuario.Id),
                    "recuperación de contraseña");
            }

            return RedirectToAction("RevisaTuCorreo");
        }
        private ActionResult PaginaNoEncontrada()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
            return View("~/Views/Error/NoEncontrado.cshtml");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> RestablecerContrasena(string userId, string codigo)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(codigo))
                return PaginaNoEncontrada();

            var usuario = await UserManager.FindByIdAsync(userId);
            if (usuario == null)
                return PaginaNoEncontrada();

            var tokenValido = await UserManager.VerifyUserTokenAsync(
                usuario.Id, "ResetPassword", codigo);

            if (!tokenValido)
                return PaginaNoEncontrada();

            return View(new RestablecerContrasenaViewModel
            {
                UserId = userId,
                Codigo = codigo
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RestablecerContrasena(
            RestablecerContrasenaViewModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.UserId) ||
                string.IsNullOrWhiteSpace(model.Codigo))
                return PaginaNoEncontrada();

            var usuario = await UserManager.FindByIdAsync(model.UserId);
            if (usuario == null)
                return PaginaNoEncontrada();

            var tokenValido = await UserManager.VerifyUserTokenAsync(
                usuario.Id, "ResetPassword", model.Codigo);

            if (!tokenValido)
                return PaginaNoEncontrada();

            if (!ModelState.IsValid)
                return View(model);

            var resultado = await UserManager.ResetPasswordAsync(
                usuario.Id, model.Codigo, model.Contrasena);

            if (resultado.Succeeded)
                return RedirectToAction("Login");

            tokenValido = await UserManager.VerifyUserTokenAsync(
                usuario.Id, "ResetPassword", model.Codigo);

            if (!tokenValido)
                return PaginaNoEncontrada();

            foreach (var error in resultado.Errors)
                ModelState.AddModelError("", error);

            return View(model);
        }
        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = await UserManager.FindByEmailAsync(model.Correo.Trim());
            if (usuario == null)
            {
                ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                return View(model);
            }

            if (await UserManager.IsLockedOutAsync(usuario.Id))
            {
                ModelState.AddModelError("", "Cuenta bloqueada por 10 minutos debido a varios intentos fallidos.");
                return View(model);
            }

            if (!await UserManager.CheckPasswordAsync(usuario, model.Contrasena))
            {
                var fallo = await UserManager.AccessFailedAsync(usuario.Id);
                if (!fallo.Succeeded)
                {
                    foreach (var error in fallo.Errors)
                        ModelState.AddModelError("", error);
                    return View(model);
                }

                var bloqueada = await UserManager.IsLockedOutAsync(usuario.Id);
                ModelState.AddModelError("", bloqueada
                    ? "Cuenta bloqueada por 10 minutos debido a varios intentos fallidos."
                    : "Correo o contraseña incorrectos.");
                return View(model);
            }

            var reinicio = await UserManager.ResetAccessFailedCountAsync(usuario.Id);
            if (!reinicio.Succeeded)
            {
                foreach (var error in reinicio.Errors)
                    ModelState.AddModelError("", error);
                return View(model);
            }

            if (usuario.Estado == EstadoUsuario.Suspendido)
            {
                ModelState.AddModelError("", "Esta cuenta se encuentra suspendida.");
                return View(model);
            }

            if (!await UserManager.IsEmailConfirmedAsync(usuario.Id))
            {
                ModelState.AddModelError("", "Debe confirmar su correo antes de iniciar sesión.");
                return View(model);
            }

            await SignInManager.SignInAsync(usuario, model.Recordarme, rememberBrowser: false);
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Registro(RegistroViewModel model)
        {
            if (!model.AceptaTerminos)
                ModelState.AddModelError("AceptaTerminos", "Debe aceptar los términos para continuar.");

            if (!model.EsMayorDe18)
                ModelState.AddModelError("EsMayorDe18", "Debe confirmar que es mayor de 18 años.");

            if (!ModelState.IsValid) return View(model);

            string alias = model.Alias.Trim();
            string correo = model.Correo.Trim();

            if (Db.Users.Any(u => u.Alias.ToLower() == alias.ToLower()))
            {
                ModelState.AddModelError("Alias", "Este alias ya está registrado.");
                return View(model);
            }

            if (await UserManager.FindByEmailAsync(correo) != null)
            {
                ModelState.AddModelError("Correo", "Este correo ya está registrado.");
                return View(model);
            }

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var usuario = new ApplicationUser
                    {
                        UserName = alias,
                        Alias = alias,
                        Email = correo,
                        FechaRegistroUtc = DateTime.UtcNow,
                        Estado = EstadoUsuario.Activo,
                        LockoutEnabled = true
                    };

                    var createResult = await UserManager.CreateAsync(usuario, model.Contrasena);
                    if (!createResult.Succeeded)
                    {
                        transaction.Rollback();
                        foreach (var error in createResult.Errors) ModelState.AddModelError("", error);
                        return View(model);
                    }

                    if (!Db.Roles.Any(r => r.Name == "Comprador"))
                    {
                        Db.Roles.Add(new IdentityRole("Comprador"));
                        await Db.SaveChangesAsync();
                    }

                    var roleResult = await UserManager.AddToRoleAsync(usuario.Id, "Comprador");
                    if (!roleResult.Succeeded)
                    {
                        transaction.Rollback();
                        foreach (var error in roleResult.Errors) ModelState.AddModelError("", error);
                        return View(model);
                    }

                    // Se ajusta que el saldo inicial sea 0, ya que no se desea otorgar un saldo inicial al registrarse
                    // asi evitando el fraude de multicuentas

                    var billetera = new Billetera
                    {
                        IdUsuario = usuario.Id,
                        SaldoDisponible = 0,
                        SaldoRetenido = 0
                    };

                    Db.Billeteras.Add(billetera);
                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    await IntentarEnvioCorreoAsync(
                        () => EnviarCorreoConfirmacionAsync(usuario.Id),
                        "confirmación de registro");

                    return RedirectToAction("RevisaTuCorreo");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    transaction.Rollback();
                    ModelState.AddModelError("", "Ocurrió un error al crear la cuenta. Verifique la configuración de la base de datos e inténtelo nuevamente.");
                    return View(model);
                }
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home");
        }
    }
}
