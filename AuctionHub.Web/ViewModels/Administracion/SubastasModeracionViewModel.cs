using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Administracion
{
    public class SubastasModeracionViewModel
    {
        public List<SubastaModeracionItemViewModel> Subastas { get; set; } = new List<SubastaModeracionItemViewModel>();
        public List<string> Estados { get; set; } = new List<string>();
        public string EstadoSeleccionado { get; set; }
    }

    public class SubastaModeracionItemViewModel
    {
        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public string Rareza { get; set; }
        public string VendedorAlias { get; set; }
        public string LiderAlias { get; set; }
        public int PrecioActual { get; set; }
        public int CantidadPujas { get; set; }
        public string FechaCierreTexto { get; set; }
        public string Estado { get; set; }
        public string MotivoBloqueo { get; set; }
        public string AdminBloqueoAlias { get; set; }
        public string FechaBloqueoTexto { get; set; }
        public bool PuedeBloquear { get; set; }
    }
}