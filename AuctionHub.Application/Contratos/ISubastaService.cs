using System.Collections.Generic;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Enums;

namespace AuctionHub.Application.Contratos
{
    public interface ISubastaService
    {
        ResultadoOperacion<string> ObtenerNombreItemParaSubastar(int idItem, string idVendedor);
        ResultadoOperacion<SubastaVendedorDto> ObtenerParaEditar(int idSubasta, string idVendedor);
        ResultadoOperacion<int> GuardarBorrador(GuardarSubastaDto dto, string idVendedor);
        ResultadoOperacion<int> CrearYPublicar(GuardarSubastaDto dto, string idVendedor);
        ResultadoOperacion EditarBorrador(int idSubasta, GuardarSubastaDto dto, string idVendedor, bool publicar = false);
        ResultadoOperacion PublicarBorrador(int idSubasta, string idVendedor);
        ResultadoOperacion EliminarBorrador(int idSubasta, string idVendedor);
        ResultadoOperacion Cancelar(int idSubasta, string idVendedor);
        List<SubastaVendedorDto> ObtenerMisSubastas(string idVendedor, EstadoSubasta? estado = null);
        List<VentaDto> ObtenerMisVentas(string idVendedor);
    }
}
