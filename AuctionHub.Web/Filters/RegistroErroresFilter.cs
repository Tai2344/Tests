using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;

namespace AuctionHub.Web.Filters
{
    public class RegistroErroresFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.ExceptionHandled)
                return;

            try
            {
                var rutaCarpeta = filterContext.HttpContext
                    .Server.MapPath("~/App_Data");

                if (!Directory.Exists(rutaCarpeta))
                    Directory.CreateDirectory(rutaCarpeta);

                var rutaArchivo = Path.Combine(
                    rutaCarpeta,
                    "Errores.log");

                var mensaje =
                    "Fecha: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    Environment.NewLine +
                    "Usuario: " + filterContext.HttpContext.User.Identity.Name +
                    Environment.NewLine +
                    "URL: " + filterContext.HttpContext.Request.Url +
                    Environment.NewLine +
                    "Error: " + filterContext.Exception +
                    Environment.NewLine +
                    "----------------------------------------" +
                    Environment.NewLine;

                File.AppendAllText(rutaArchivo, mensaje);
            }
            catch
            {
                
            }

            filterContext.ExceptionHandled = true;

            filterContext.Result = new RedirectToRouteResult(
                new System.Web.Routing.RouteValueDictionary
                {
                    { "controller", "Error" },
                    { "action", "ErrorServidor" }
                });
        }
    }
}