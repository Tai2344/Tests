using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Pujas
{
    public class MisPujasViewModel
    {
        public List<PujaFilaViewModel> Pujas { get; set; }
            = new List<PujaFilaViewModel>();
    }

    public class PujaFilaViewModel
    {
        public int SubastaId { get; set; }
        public string NombreItem { get; set; }
        public int Monto { get; set; }
        public int PrecioActual { get; set; }
        public string FechaCierreTexto { get; set; }
        public string Estado { get; set; }
    }
}
