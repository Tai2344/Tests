using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using AuctionHub.Application.Contratos;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Web.ViewModels.Inventario;
using AuctionHub.Web.ViewModels.Items;

namespace AuctionHub.Web.Controllers
{
    public class InventarioController : Controller
    {
        private readonly ICierreService _cierre;

        public InventarioController(ICierreService cierre)
        {
            _cierre = cierre;
        }

        [Authorize]
        public ActionResult Index()
        {
            if (User.IsInRole("Administrador"))
                return RedirectToAction("Index", "Home");

            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            _cierre.CerrarVencidas();

            using (var db = new AuctionHubContext())
            {
                var alias = User.Identity.Name;
                var usuario = db.Users.Single(u => u.Alias == alias);

                var model = new InventarioViewModel
                {
                    EsVendedor = User.IsInRole("Vendedor")
                };

                var items = db.Items
                    .AsNoTracking()
                    .Include(i => i.Juego)
                    .Where(i => i.IdPropietario == usuario.Id)
                    .OrderByDescending(i => i.FechaCreacionUtc)
                    .ThenByDescending(i => i.Id)
                    .ToList();

                model.Items = items.Select(i => new ItemCardViewModel
                {
                    Id = i.Id,
                    Nombre = i.Nombre,
                    NombreJuego = i.Juego.Nombre,
                    Rareza = i.Rareza.ToString() == "Epica"
                        ? "Épica"
                        : i.Rareza.ToString(),
                    ImagenRuta = i.ImagenRuta,
                    EstadoItem = ObtenerNombreEstado(i.Estado.ToString()),
                    MostrarAccionCrearSubasta = model.EsVendedor
                        && i.Estado.ToString() == "EnInventario"
                }).ToList();

                return View(model);
            }
        }

        private static string ObtenerNombreEstado(string estado)
        {
            switch (estado)
            {
                case "EnInventario":
                    return "En inventario";
                case "EnSubasta":
                    return "En subasta";
                default:
                    return estado;
            }
        }
    }
}
