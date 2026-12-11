using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using TuProyecto.Models.Account;

namespace TuProyecto.Controllers
{
    // Flujos que dependen del correo: confirmar cuenta y recuperar contraseña.
    // Requiere que el AccountController del proyecto destino sea "partial".
    public partial class AccountController
    {
        // Nombre propio para no chocar con un UserManager que ya exista en el controller.
        private ApplicationUserManager CorreoUserManager
        {
            get { return HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
        }

        // ---------- Confirmación de cuenta ----------

        // Llamar desde Registro, después de CreateAsync exitoso.
        private async Task EnviarCorreoConfirmacionAsync(string userId)
        {
            var token = await CorreoUserManager.GenerateEmailConfirmationTokenAsync(userId);

            var url = Url.Action("ConfirmarCorreo", "Account",
                new { userId = userId, codigo = token },
                Request.Url.Scheme);

            await CorreoUserManager.SendEmailAsync(userId,
                "Confirme su correo",
                "Para activar su cuenta haga clic <a href=\"" + HttpUtility.HtmlEncode(url) + "\">aquí</a>. " +
                "El vínculo tiene vigencia limitada.");
        }

        [HttpGet, AllowAnonymous]
        public ActionResult RegistroConfirmacion()
        {
            return View();
        }

        [HttpGet, AllowAnonymous]
        public async Task<ActionResult> ConfirmarCorreo(string userId, string codigo)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(codigo))
                return View(false);

            var usuario = await CorreoUserManager.FindByIdAsync(userId);
            if (usuario == null) return View(false);

            var resultado = await CorreoUserManager.ConfirmEmailAsync(userId, codigo);
            return View(resultado.Succeeded);
        }

        // ---------- Olvidé mi contraseña ----------

        [HttpGet, AllowAnonymous]
        public ActionResult OlvideContrasena()
        {
            return View(new OlvideContrasenaViewModel());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<ActionResult> OlvideContrasena(OlvideContrasenaViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var usuario = await CorreoUserManager.FindByEmailAsync(modelo.Correo);

            if (usuario != null && await CorreoUserManager.IsEmailConfirmedAsync(usuario.Id))
            {
                var token = await CorreoUserManager.GeneratePasswordResetTokenAsync(usuario.Id);

                var url = Url.Action("RestablecerContrasena", "Account",
                    new { userId = usuario.Id, codigo = token },
                    Request.Url.Scheme);

                await CorreoUserManager.SendEmailAsync(usuario.Id,
                    "Restablecer contraseña",
                    "Recibimos una solicitud para restablecer su contraseña. " +
                    "Para elegir una nueva haga clic <a href=\"" + HttpUtility.HtmlEncode(url) + "\">aquí</a>. " +
                    "El vínculo tiene vigencia limitada. " +
                    "Si usted no lo solicitó, ignore este mensaje.");
            }

            // Misma respuesta exista o no la cuenta.
            return RedirectToAction("OlvideContrasenaConfirmacion");
        }

        [HttpGet, AllowAnonymous]
        public ActionResult OlvideContrasenaConfirmacion()
        {
            return View();
        }

        // ---------- Restablecer contraseña ----------

        [HttpGet, AllowAnonymous]
        public ActionResult RestablecerContrasena(string userId, string codigo)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(codigo))
                return RedirectToAction("OlvideContrasena");

            return View(new RestablecerContrasenaViewModel
            {
                UserId = userId,
                Codigo = codigo
            });
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<ActionResult> RestablecerContrasena(RestablecerContrasenaViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var usuario = await CorreoUserManager.FindByIdAsync(modelo.UserId);
            if (usuario == null)
            {
                // No revelar si la cuenta existe.
                return RedirectToAction("RestablecerContrasenaConfirmacion");
            }

            var resultado = await CorreoUserManager.ResetPasswordAsync(
                usuario.Id, modelo.Codigo, modelo.Password);

            if (resultado.Succeeded)
                return RedirectToAction("RestablecerContrasenaConfirmacion");

            foreach (var error in resultado.Errors)
                ModelState.AddModelError("", error);

            return View(modelo);
        }

        [HttpGet, AllowAnonymous]
        public ActionResult RestablecerContrasenaConfirmacion()
        {
            return View();
        }
    }
}
