using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionHub.Application.Contratos;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Application.Features.Pujas;

namespace AuctionHub.Infrastructure.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly AuctionHubContext _db;

        public CatalogoService(AuctionHubContext db)
        {
            _db = db;
        }
        public ResultadoCatalogoDto ObtenerCatalogo(FiltroCatalogoDto filtro)
        {
            filtro = filtro ?? new FiltroCatalogoDto();

            var ahoraUtc = DateTime.UtcNow;
            var limite24hUtc = ahoraUtc.AddHours(24);

            var query = _db.Subastas
                .AsNoTracking()
                .Where(s => s.Estado == EstadoSubasta.Activa && s.FechaCierreUtc > ahoraUtc);

            if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            {
                var texto = filtro.Busqueda.Trim();
                query = query.Where(s =>
                    s.Item.Nombre.Contains(texto) ||
                    s.Item.Juego.Nombre.Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Juego))
            {
                var juego = filtro.Juego.Trim();
                query = query.Where(s => s.Item.Juego.Nombre == juego);
            }

            if (filtro.Rareza.HasValue)
            {
                var rareza = filtro.Rareza.Value;
                query = query.Where(s => s.Item.Rareza == rareza);
            }

            if (filtro.PrecioMin.HasValue)
            {
                var min = filtro.PrecioMin.Value;
                query = query.Where(s => (s.PrecioActual ?? s.PrecioBase) >= min);
            }

            if (filtro.PrecioMax.HasValue)
            {
                var max = filtro.PrecioMax.Value;
                query = query.Where(s => (s.PrecioActual ?? s.PrecioBase) <= max);
            }

            if (filtro.SoloTerminanEn24h)
            {
                query = query.Where(s => s.FechaCierreUtc <= limite24hUtc);
            }

            var totalRegistros = query.Count();
            var tamanoPagina = filtro.TamanoPagina > 0 ? filtro.TamanoPagina : 9;
            var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
            var pagina = filtro.Pagina < 1 ? 1 : (filtro.Pagina > totalPaginas ? totalPaginas : filtro.Pagina);

            IOrderedQueryable<AuctionHub.Domain.Entities.Subasta> ordenada;
            switch (filtro.Orden)
            {
                case "precio-menor":
                    ordenada = query
                        .OrderBy(s => s.PrecioActual ?? s.PrecioBase)
                        .ThenBy(s => s.FechaCierreUtc);
                    break;
                case "precio-mayor":
                    ordenada = query
                        .OrderByDescending(s => s.PrecioActual ?? s.PrecioBase)
                        .ThenBy(s => s.FechaCierreUtc);
                    break;
                case "finalizar":
                    ordenada = query
                        .OrderBy(s => s.FechaCierreUtc)
                        .ThenBy(s => s.Id);
                    break;
                default:
                    ordenada = query
                        .OrderByDescending(s => s.FechaInicioUtc ?? s.FechaCierreUtc)
                        .ThenByDescending(s => s.Id);
                    break;
            }

            var subastas = ordenada
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .Select(s => new SubastaResumenDto
                {
                    Id = s.Id,
                    NombreItem = s.Item.Nombre,
                    NombreJuego = s.Item.Juego.Nombre,
                    Rareza = s.Item.Rareza,
                    ImagenRuta = s.Item.ImagenRuta,
                    PrecioBase = s.PrecioBase,
                    PrecioActual = s.PrecioActual,
                    PrecioMostrado = s.PrecioActual ?? s.PrecioBase,
                    CantidadPujas = s.Pujas.Count(),
                    FechaInicioUtc = s.FechaInicioUtc,
                    FechaCierreUtc = s.FechaCierreUtc,
                    TerminaEn24h = s.FechaCierreUtc <= limite24hUtc
                })
                .ToList();

            var juegosDisponibles = _db.Juegos
                .AsNoTracking()
                .Where(j => j.Activo)
                .OrderBy(j => j.Nombre)
                .Select(j => j.Nombre)
                .ToList();

            return new ResultadoCatalogoDto
            {
                Subastas = subastas,
                JuegosDisponibles = juegosDisponibles,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };
        }
        public SubastaDetalleDto ObtenerDetalle(int idSubasta, string idUsuario)
        {
            var s = _db.Subastas
                .AsNoTracking()
                .Include(x => x.Item.Juego)
                .Include(x => x.Item.Atributos)
                .FirstOrDefault(x => x.Id == idSubasta);

            if (s == null)
            {
                return null;
            }

            bool esDuenio = idUsuario != null && s.IdVendedor == idUsuario;

            // Un borrador nunca se publicó: solo lo ve su dueño
            if (s.Estado == EstadoSubasta.Borrador && !esDuenio)
            {
                return null;
            }

            var pujasQ = _db.Pujas.AsNoTracking().Where(p => p.IdSubasta == idSubasta);
            int cantidad = pujasQ.Count();

            var historial = (from p in pujasQ
                             join u in _db.Users on p.IdPostor equals u.Id
                             orderby p.Monto descending, p.FechaUtc descending
                             select new PujaDto
                             {
                                 Alias = u.UserName,
                                 Monto = p.Monto,
                                 FechaUtc = p.FechaUtc,
                                 EsGanadora = p.EsGanadora
                             }).Take(50).ToList();

            var idVendedor = s.IdVendedor;
            var aliasVendedor = _db.Users
                .Where(u => u.Id == idVendedor)
                .Select(u => u.UserName)
                .FirstOrDefault();

            string aliasLider = null;
            bool mostrarLider = s.Estado == EstadoSubasta.Activa
                || s.Estado == EstadoSubasta.EnCierre
                || s.Estado == EstadoSubasta.Adjudicada;
            if (mostrarLider && s.IdGanadorActual != null)
            {
                var idLider = s.IdGanadorActual;
                aliasLider = _db.Users
                    .Where(u => u.Id == idLider)
                    .Select(u => u.UserName)
                    .FirstOrDefault();
            }

            bool participo = false, gano = false, perdio = false, esLider = false;
            int saldo = 0;

            if (idUsuario != null)
            {
                participo = pujasQ.Any(p => p.IdPostor == idUsuario);

                esLider = s.IdGanadorActual == idUsuario
                    && (s.Estado == EstadoSubasta.Activa || s.Estado == EstadoSubasta.EnCierre);

                gano = s.Estado == EstadoSubasta.Adjudicada
                    && (s.IdGanadorActual == idUsuario
                        || pujasQ.Any(p => p.IdPostor == idUsuario && p.EsGanadora));

                perdio = participo && !gano
                    && (s.Estado == EstadoSubasta.Adjudicada
                        || s.Estado == EstadoSubasta.Desierta
                        || s.Estado == EstadoSubasta.Bloqueada);

                saldo = _db.Billeteras
                    .AsNoTracking()
                    .Where(b => b.IdUsuario == idUsuario)
                    .Select(b => b.SaldoDisponible)
                    .FirstOrDefault();
            }

            return new SubastaDetalleDto
            {
                Id = s.Id,
                NombreItem = s.Item.Nombre,
                NombreJuego = s.Item.Juego.Nombre,
                Rareza = s.Item.Rareza,
                ImagenRuta = s.Item.ImagenRuta,
                Descripcion = s.Item.Descripcion,
                IdVendedor = s.IdVendedor,
                VendedorAlias = aliasVendedor,
                AliasLider = aliasLider,
                PrecioBase = s.PrecioBase,
                PrecioActual = s.PrecioActual ?? s.PrecioBase,
                IncrementoMinimo = s.IncrementoMinimo,
                PujaMinima = ReglasPuja.PujaMinima(s.PrecioBase, s.PrecioActual, s.IncrementoMinimo),
                CantidadPujas = cantidad,
                FechaCierreUtc = s.FechaCierreUtc,
                Estado = s.Estado,
                MotivoBloqueo = s.MotivoBloqueo,
                SaldoDisponible = saldo,
                EsLider = esLider,
                ParticipoEnLaSubasta = participo,
                GanoLaSubasta = gano,
                PerdioLaSubasta = perdio,
                Atributos = s.Item.Atributos
                    .OrderBy(a => a.Id)
                    .Select(a => new AtributoDetalleDto { Clave = a.Clave, Valor = a.Valor })
                    .ToList(),
                Historial = historial
            };
        }
    }
}