using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AuctionHub.Application.Features.Subastas;

namespace AuctionHub.Application.Contratos

{
    public interface ICatalogoService
    {
        // PERSONA C: listado con filtros, orden y paginación
        ResultadoCatalogoDto ObtenerCatalogo(FiltroCatalogoDto filtro);

    
        
        
        
        // PERSONA E: detalle. idUsuario es null si es anónimo; devuelve null si no existe o no es visible.
        SubastaDetalleDto ObtenerDetalle(int idSubasta, string idUsuario);
    }
}
