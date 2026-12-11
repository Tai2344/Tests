using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Domain.Enums
{
    public enum EstadoSubasta
    {
        Borrador = 0, Activa = 1, EnCierre = 2, Adjudicada = 3,
        Desierta = 4, Cancelada = 5, Bloqueada = 6
    }
}