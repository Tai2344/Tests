using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace AuctionHub.Web.ViewModels.Perfil
{
    public class PerfilViewModel
    {
        public string Alias { get; set; }
        public string Correo { get; set; }
        public string Documento { get; set; }
        public DateTime FechaRegistroUtc { get; set; }
        public bool EsVendedor { get; set; }
        public bool EsAdministrador { get; set; }
        public string EstadoSolicitud { get; set; }
        public string MotivoRechazo { get; set; }
    }
}
