using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionHub.Application.Contratos
{
    public interface ICierreService
    {
        // Resuelve todas las subastas vencidas. Lo llaman los controladores
        // antes de mostrar o modificar datos; nunca los servicios.
        void CerrarVencidas();
    }
}