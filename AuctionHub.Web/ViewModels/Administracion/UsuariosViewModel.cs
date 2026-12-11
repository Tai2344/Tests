using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Administracion
{
    public class UsuariosViewModel
    {
        public List<UsuarioItemViewModel> Usuarios { get; set; } = new List<UsuarioItemViewModel>();
        public string Busqueda { get; set; }
        public string EstadoSeleccionado { get; set; }
    }

    public class UsuarioItemViewModel
    {
        public string Id { get; set; }
        public string Alias { get; set; }
        public string Correo { get; set; }
        public string Roles { get; set; }
        public string Estado { get; set; }
        public string FechaRegistroTexto { get; set; }
        public int SubastasVigentes { get; set; }
        public int PujasVigentes { get; set; }
        public bool EsAdministrador { get; set; }
    }
}