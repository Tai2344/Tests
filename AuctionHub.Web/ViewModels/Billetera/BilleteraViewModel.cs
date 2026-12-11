using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Billetera
{
    public class BilleteraViewModel
    {
        public int SaldoDisponible { get; set; }
        public int SaldoRetenido { get; set; }
        public int SaldoTotal { get; set; }

        public List<MovimientoViewModel> Movimientos { get; set; }
            = new List<MovimientoViewModel>();
    }
}