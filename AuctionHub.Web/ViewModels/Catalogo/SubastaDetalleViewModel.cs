using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AuctionHub.Web.ViewModels.Catalogo;

namespace AuctionHub.Web.ViewModels.Catalogo
{
    public class SubastaDetalleViewModel
    {
        public int Id { get; set; }
        public string NombreItem { get; set; }
        public string NombreJuego { get; set; }
        public string Rareza { get; set; }
        public string ImagenRuta { get; set; }
        public string Descripcion { get; set; }

        public string VendedorAlias { get; set; }
        public string InicialVendedor { get; set; }
        public string LiderAlias { get; set; }

        public int PrecioBase { get; set; }
        public int PrecioActual { get; set; }
        public int IncrementoMinimo { get; set; }
        public int SiguientePujaMinima { get; set; }
        public int CantidadPujas { get; set; }

        public string TiempoRestanteTexto { get; set; }
        public string FechaCierreTexto { get; set; }
        public string EstadoSubasta { get; set; }
        public string MotivoBloqueo { get; set; }

        public int SaldoDisponible { get; set; }

        public bool UsuarioAutenticado { get; set; }
        public bool EsVendedorPropietario { get; set; }
        public bool EstaLiderando { get; set; }
        public bool FuiSuperado { get; set; }
        public bool SubastaCerrada { get; set; }
        public bool SubastaBloqueada { get; set; }
        public bool SubastaDesierta { get; set; }
        public bool GanoLaSubasta { get; set; }
        public bool PerdioLaSubasta { get; set; }

        public bool PuedePujar { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeCancelar { get; set; }
        public bool PuedeActualizar { get; set; }

        public List<AtributoItemViewModel> Atributos { get; set; }
            = new List<AtributoItemViewModel>();

        public List<PujaDetalleViewModel> HistorialPujas { get; set; }
            = new List<PujaDetalleViewModel>();
    }

    public class AtributoItemViewModel
    {
        public string Nombre { get; set; }
        public string Valor { get; set; }
    }

    public class PujaDetalleViewModel
    {
        public string UsuarioAlias { get; set; }
        public int Monto { get; set; }
        public string FechaTexto { get; set; }
    }
}