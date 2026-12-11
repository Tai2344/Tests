using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using System.Net;
using System.Net.Http;
using System.Web.Helpers;
using System.Web.Http.Controllers;

namespace AuctionHub.Web.Filters
{
    public class ValidarTokenApiAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(
            HttpActionContext actionContext)
        {
            var metodo = actionContext.Request.Method.Method;

            
            if (metodo == "GET" || metodo == "HEAD" || metodo == "OPTIONS")
            {
                base.OnActionExecuting(actionContext);
                return;
            }

            var cookie = actionContext.Request.Headers
                .GetCookies()
                .SelectMany(c => c.Cookies)
                .FirstOrDefault(c => c.Name == "__RequestVerificationToken");

            var encabezado = actionContext.Request.Headers
                .Contains("RequestVerificationToken")
                ? actionContext.Request.Headers
                    .GetValues("RequestVerificationToken")
                    .FirstOrDefault()
                : null;

            if (cookie == null ||
                string.IsNullOrWhiteSpace(cookie.Value) ||
                string.IsNullOrWhiteSpace(encabezado))
            {
                actionContext.Response =
                    actionContext.Request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { mensaje = "Falta el token antifalsificación." });

                return;
            }

            try
            {
                AntiForgery.Validate(cookie.Value, encabezado);
            }
            catch
            {
                actionContext.Response =
                    actionContext.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        new { mensaje = "El token antifalsificación no es válido." });

                return;
            }

            base.OnActionExecuting(actionContext);
        }
    }
}