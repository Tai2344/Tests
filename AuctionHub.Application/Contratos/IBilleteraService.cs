using AuctionHub.Application.Features.Billeteras;

namespace AuctionHub.Application.Contratos
{
    public interface IBilleteraService
    {
        ResultadoOperacion<BilleteraDto> Obtener(
            string idUsuario,
            bool incluirMovimientos = true);

        ResultadoOperacion Retener(
            string idUsuario,
            int monto,
            int idSubasta);

        void Liberar(
            string idUsuario,
            int monto,
            int idSubasta);

        void Pagar(
            string idComprador,
            int monto,
            int idSubasta);

        void Cobrar(
            string idVendedor,
            int monto,
            int idSubasta);

        void DescontarComision(
            string idVendedor,
            int monto,
            int idSubasta);

        ResultadoOperacion Recargar(
            string idUsuario,
            int monto);
    }
}