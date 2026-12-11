using System.Collections.Generic;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Contratos
{
    public interface IModeracionService
    {
        // estado == null devuelve todas (menos los borradores)
        List<SubastaModeracionDto> ObtenerSubastas(EstadoSubasta? estado);

        // Solo bloquea subastas Activa. Motivo de 10 a 200 caracteres.
        ResultadoOperacion Bloquear(int idSubasta, string motivo, string idAdmin);
    }
}