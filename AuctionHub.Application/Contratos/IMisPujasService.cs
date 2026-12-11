using System.Collections.Generic;
using AuctionHub.Application.Features.Pujas;

namespace AuctionHub.Application.Contratos
{
    public interface IMisPujasService
    {
        // Una fila por subasta en la que el usuario pujó
        List<MiPujaDto> ObtenerMisPujas(string idUsuario);
    }
}