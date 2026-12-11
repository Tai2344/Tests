using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using AuctionHub.Application.Contratos;
using AuctionHub.Web.Filters;
using AuctionHub.Web.Helpers;
using AuctionHub.Web.ViewModels.Pujas;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Controllers
{
    public class PujasController : Controller
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-CR");

        private readonly ICierreService _cierre;
        private readonly IMisPujasService _misPujas;

        public PujasController(ICierreService cierre, IMisPujasService misPujas)
        {
            _cierre = cierre;
            _misPujas = misPujas;
        }

        [Authorize]
        [UsuarioActivo]
        public ActionResult Index()
        {
            if (User.IsInRole("Administrador"))
                return RedirectToAction("Index", "Home");

            _cierre.CerrarVencidas();

            var pujas = _misPujas.ObtenerMisPujas(User.Identity.GetUserId());

            var model = new MisPujasViewModel
            {
                Pujas = pujas.Select(p => new PujaFilaViewModel
                {
                    SubastaId = p.IdSubasta,
                    NombreItem = p.NombreItem,
                    Monto = p.MiMonto,
                    PrecioActual = p.PrecioActual,
                    FechaCierreTexto = p.Estado == "Liderando" || p.Estado == "Superado"
                        ? FechaHelper.AHoraLocal(p.FechaCierreUtc).ToString("dd MMM, HH:mm", Cultura)
                        : "Finalizada",
                    Estado = p.Estado
                }).ToList()
            };

            return View(model);
        }
    }
}
