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

            if (usuario.Estado == EstadoUsuario.Suspendido)
            {
                ModelState.AddModelError("", "Esta cuenta se encuentra suspendida.");
                return View(model);
            }

            var resultado = await SignInManager.PasswordSignInAsync(
                usuario.UserName, model.Contrasena, model.Recordarme, shouldLockout: true);

            if (resultado == SignInStatus.Success)
                return RedirectToAction("Index", "Home");

            if (resultado == SignInStatus.LockedOut)
                ModelState.AddModelError("", "Cuenta bloqueada por 10 minutos debido a varios intentos fallidos.");
            else
                ModelState.AddModelError("", "Correo o contraseña incorrectos.");

            return View(model);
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
                    // asi evitando el fraude de multicuentas. 

                    var billetera = new Billetera
                    {
                        IdUsuario = usuario.Id,
                        SaldoDisponible = 0,
                        SaldoRetenido = 0
                    };

                    Db.Billeteras.Add(billetera);
                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    await SignInManager.SignInAsync(usuario, isPersistent: false, rememberBrowser: false);
                    return RedirectToAction("Index", "Home");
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
