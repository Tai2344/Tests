using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using System.IO;
using System.Net;
using System.Net.Http;

namespace AuctionHub.Web.Filters
{
    public class ErroresApiFilter : ExceptionFilterAttribute
    {
        public override void OnException(
            HttpActionExecutedContext context)
        {
            try
            {
                var http = HttpContext.Current;
                var carpeta = http.Server.MapPath("~/App_Data");

                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                var archivo = Path.Combine(carpeta, "Errores.log");

                var mensaje =
                    "Fecha: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    Environment.NewLine +
                    "URL: " + context.Request.RequestUri +
                    Environment.NewLine +
                    "Error API: " + context.Exception +
                    Environment.NewLine +
                    "----------------------------------------" +
                    Environment.NewLine;

                File.AppendAllText(archivo, mensaje);
            }
            catch
            {
                
            }

            context.Response = context.Request.CreateResponse(
                HttpStatusCode.InternalServerError,
                new
                {
                    mensaje = "Ocurrió un error interno al procesar la solicitud."
                });
        }
    }
}