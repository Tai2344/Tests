using System.Linq;
using System.Net;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using Microsoft.AspNet.Identity;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Pujas;
using AuctionHub.Web.Filters;

namespace AuctionHub.Web.Controllers.Api
{
    [RoutePrefix("api/subastas")]
    public class PujasApiController : ApiController
    {
        private readonly IPujaService _pujaService;
        private readonly ICierreService _cierreService;

        public PujasApiController(
            IPujaService pujaService,
            ICierreService cierreService)
        {
            _pujaService = pujaService;
            _cierreService = cierreService;
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("{id:int}/estado")]
        public IHttpActionResult Estado(int id)
        {
            _cierreService.CerrarVencidas();

            var estado = _pujaService.ObtenerEstado(id);

            if (estado == null)
                return NotFound();

            return Ok(estado);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("{id:int}/pujas")]
        public IHttpActionResult Historial(int id)
        {
            _cierreService.CerrarVencidas();

            var estado = _pujaService.ObtenerEstado(id);

            if (estado == null)
                return NotFound();

            return Ok(estado.Historial);
        }

        [HttpPost]
        [Authorize(Roles = "Comprador,Vendedor")]
        [ValidarTokenApi]
        [UsuarioActivoApi]
        [Route("{id:int}/pujas")]
        public IHttpActionResult Pujar(int id, PujarDto model)
        {
            if (!TokenValido())
            {
                return Content(
                    HttpStatusCode.BadRequest,
                    new
                    {
                        Mensaje = "El token de seguridad no es válido. "
                            + "Recarga la página."
                    });
            }

            if (id <= 0 || model == null
    || !ModelState.IsValid || model.Monto <= 0)
            {
                return Content(
                    HttpStatusCode.BadRequest,
                    new
                    {
                        Mensaje = "Ingresa una subasta y un monto válidos."
                    });
            }

            _cierreService.CerrarVencidas();

            if (_pujaService.ObtenerEstado(id) == null)
                return NotFound();

            var resultado = _pujaService.Pujar(
                id,
                model.Monto,
                User.Identity.GetUserId());

            if (!resultado.Exito)
            {
                return Content(
                    HttpStatusCode.Conflict,
                    new { Mensaje = resultado.Mensaje });
            }

            return Ok(resultado);
        }

        private bool TokenValido()
        {
            System.Collections.Generic.IEnumerable<string> valores;

            if (!Request.Headers.TryGetValues(
                "RequestVerificationToken",
                out valores))
            {
                return false;
            }

            var tokens = valores.ToArray();

            if (tokens.Length != 1
                || string.IsNullOrWhiteSpace(tokens[0]))
            {
                return false;
            }

            var contexto = HttpContext.Current;

            if (contexto == null)
                return false;

            var cookie = contexto.Request.Cookies[
                AntiForgeryConfig.CookieName];

            if (cookie == null
                || string.IsNullOrWhiteSpace(cookie.Value))
            {
                return false;
            }

            try
            {
                AntiForgery.Validate(cookie.Value, tokens[0]);
                return true;
            }
            catch (System.Web.Mvc.HttpAntiForgeryException)
            {
                return false;
            }
        }
    }
}