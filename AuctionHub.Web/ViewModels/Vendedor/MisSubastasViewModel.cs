using System.Collections.Generic;

namespace AuctionHub.Web.ViewModels.Vendedor
{
    public class MisSubastasViewModel
    {
        public List<MisSubastaItemViewModel> Subastas { get; set; } = new List<MisSubastaItemViewModel>();
        public List<string> Estados { get; set; } = new List<string>();
        public string EstadoSeleccionado { get; set; }
    }

    public class MisSubastaItemViewModel
    {
        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public string Rareza { get; set; }
        public string Estado { get; set; }
        public int PrecioBase { get; set; }
        public int PrecioActual { get; set; }
        public int CantidadPujas { get; set; }
        public string FechaCierreTexto { get; set; }
        public string MotivoBloqueo { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeEliminar { get; set; }
        public bool PuedePublicar { get; set; }
        public bool PuedeCancelar { get; set; }
    }
}