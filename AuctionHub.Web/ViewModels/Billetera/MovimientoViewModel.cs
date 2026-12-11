using System;

namespace AuctionHub.Web.ViewModels.Billetera
{
    public class MovimientoViewModel
    {
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public int Monto { get; set; }
        public int SaldoDisponibleResultante { get; set; }
        public int SaldoRetenidoResultante { get; set; }
    }
}