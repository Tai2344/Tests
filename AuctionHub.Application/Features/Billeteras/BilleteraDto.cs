using System;
using System.Collections.Generic;

namespace AuctionHub.Application.Features.Billeteras
{
    public class BilleteraDto
    {
        public int SaldoDisponible { get; set; }
        public int SaldoRetenido { get; set; }
        public int SaldoTotal => SaldoDisponible + SaldoRetenido;

        public List<MovimientoBilleteraDto> Movimientos { get; set; }
            = new List<MovimientoBilleteraDto>();
    }

    public class MovimientoBilleteraDto
    {
        public int Id { get; set; }
        public DateTime FechaUtc { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public int Monto { get; set; }
        public int SaldoDisponibleResultante { get; set; }
        public int SaldoRetenidoResultante { get; set; }
        public int? IdSubasta { get; set; }
    }
}