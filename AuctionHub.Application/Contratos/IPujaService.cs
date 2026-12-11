using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionHub.Application.Features.Pujas;


namespace AuctionHub.Application.Contratos
{
    public interface IPujaService
    {
        // Error con mensaje claro: monto bajo, saldo insuficiente, ya lidera,
        // es el vendedor, subasta cerrada, choque de concurrencia.
        ResultadoOperacion<EstadoEnVivoDto> Pujar(int idSubasta, int monto, string idPostor);

        // Devuelve null si la subasta no existe o no es visible.
        // No llama al cierre: el controlador ejecuta CerrarVencidas() antes de llamarlo.
        EstadoEnVivoDto ObtenerEstado(int idSubasta);

        //PERSONA B (agrega aquí lo demás)    
    }
}

