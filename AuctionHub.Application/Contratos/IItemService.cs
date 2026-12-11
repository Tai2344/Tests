using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionHub.Application.Features.Items;

namespace AuctionHub.Application.Contratos
{
    public interface IItemService
    {
        IEnumerable<ItemDto> ObtenerPorPropietario(string idPropietario);

        ItemDto ObtenerPorId(int idItem, string idPropietario);

        int Crear(GuardarItemDto dto, string idPropietario);

        bool Actualizar(int idItem, GuardarItemDto dto, string idPropietario);

        bool Eliminar(int idItem, string idPropietario);
    }
}