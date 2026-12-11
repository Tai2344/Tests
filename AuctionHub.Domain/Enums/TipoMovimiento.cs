using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Domain.Enums
{
    public enum TipoMovimiento
    {
        SaldoInicial = 0, RecompensaDiaria = 1, Recarga = 2, Retencion = 3,
        Liberacion = 4, Pago = 5, Cobro = 6, Comision = 7
    }
}