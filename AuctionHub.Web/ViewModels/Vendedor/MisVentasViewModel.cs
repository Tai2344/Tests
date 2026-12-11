using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Vendedor
{
    public class MisVentasViewModel
    {
        public List<VentaItemViewModel> Ventas { get; set; } = new List<VentaItemViewModel>();
        public int TotalComisiones { get; set; }
        public int TotalNeto { get; set; }
    }

    public class VentaItemViewModel
    {
        public int IdSubasta { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public string Rareza { get; set; }
        public string CompradorAlias { get; set; }
        public string FechaTexto { get; set; }
        public int PrecioFinal { get; set; }
        public int Comision { get; set; }
        public int MontoNeto { get; set; }
    }
}