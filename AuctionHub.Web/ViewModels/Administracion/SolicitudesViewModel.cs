using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Administracion
{
    public class SolicitudesViewModel
    {
        public List<SolicitudItemViewModel> Solicitudes { get; set; } = new List<SolicitudItemViewModel>();
        public List<string> Estados { get; set; } = new List<string>();
        public string EstadoSeleccionado { get; set; }
    }

    public class SolicitudItemViewModel
    {
        public int Id { get; set; }
        public string Alias { get; set; }
        public string Correo { get; set; }
        public string NombreCompleto { get; set; }
        public string Documento { get; set; }
        public string Motivo { get; set; }
        public string FechaSolicitudTexto { get; set; }
        public string Estado { get; set; }
        public string MotivoRechazo { get; set; }
        public string RevisorAlias { get; set; }
        public string FechaRevisionTexto { get; set; }
        public bool UsuarioSuspendido { get; set; }
    }
}