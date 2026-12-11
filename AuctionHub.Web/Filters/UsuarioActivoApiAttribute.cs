using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Filters
{
    public class UsuarioActivoApiAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(
            HttpActionContext actionContext)
        {
            var idUsuario = actionContext.RequestContext
                .Principal.Identity.GetUserId();

            if (string.IsNullOrWhiteSpace(idUsuario))
            {
                actionContext.Response =
                    actionContext.Request.CreateResponse(
                        HttpStatusCode.Unauthorized,
                        new { mensaje = "Debe iniciar sesión." });

                return;
            }

            using (var db = new AuctionHubContext())
            {
                var usuario = db.Users
                    .FirstOrDefault(u => u.Id == idUsuario);

                if (usuario == null ||
                    usuario.Estado == EstadoUsuario.Suspendido)
                {
                    actionContext.Response =
                        actionContext.Request.CreateResponse(
                            HttpStatusCode.Forbidden,
                            new { mensaje = "El usuario está suspendido o no existe." });

                    return;
                }
            }

            base.OnActionExecuting(actionContext);
        }
    }
}