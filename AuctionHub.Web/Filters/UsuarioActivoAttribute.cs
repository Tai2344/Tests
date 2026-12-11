using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Filters
{
    public class UsuarioActivoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var identidad = filterContext.HttpContext.User.Identity;

            if (!identidad.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult("/Account/Login");
                return;
            }

            var idUsuario = identidad.GetUserId();

            using (var db = new AuctionHubContext())
            {
                var usuario = db.Users
                    .FirstOrDefault(u => u.Id == idUsuario);

                if (usuario == null ||
                    usuario.Estado == EstadoUsuario.Suspendido)
                {
                    filterContext.Result =
                        new RedirectResult("/Error/NoAutorizado");
                    return;
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}