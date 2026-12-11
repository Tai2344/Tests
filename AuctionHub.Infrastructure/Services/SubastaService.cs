using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;

namespace AuctionHub.Infrastructure.Services
{
    public class SubastaService : ISubastaService
    {
        private readonly AuctionHubContext _db;

        public SubastaService(AuctionHubContext db)
        {
            _db = db;
        }

        public ResultadoOperacion<string> ObtenerNombreItemParaSubastar(int idItem, string idVendedor)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion<string>.Error("Debes iniciar sesión como vendedor.");
            }

            var item = _db.Items
                .AsNoTracking()
                .FirstOrDefault(i => i.Id == idItem);

            if (item == null)
            {
                return ResultadoOperacion<string>.Error("El ítem seleccionado no existe.");
            }

            if (!string.Equals(item.IdPropietario, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion<string>.Error("No tienes permisos para subastar este ítem.");
            }

            if (item.Estado != EstadoItem.EnInventario)
            {
                return ResultadoOperacion<string>.Error("Solo puedes crear subastas para ítems que estén en tu inventario.");
            }

            if (TieneSubastaVigente(item.Id))
            {
                return ResultadoOperacion<string>.Error("Este ítem ya tiene una subasta vigente.");
            }

            return ResultadoOperacion<string>.Ok(item.Nombre);
        }

        public ResultadoOperacion<SubastaVendedorDto> ObtenerParaEditar(int idSubasta, string idVendedor)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion<SubastaVendedorDto>.Error("Debes iniciar sesión como vendedor.");
            }

            var subasta = _db.Subastas
                .AsNoTracking()
                .Include(s => s.Item)
                .Include(s => s.Item.Juego)
                .FirstOrDefault(s => s.Id == idSubasta);

            if (subasta == null)
            {
                return ResultadoOperacion<SubastaVendedorDto>.Error("La subasta solicitada no existe.");
            }

            if (!string.Equals(subasta.IdVendedor, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion<SubastaVendedorDto>.Error("No tienes permisos para editar esta subasta.");
            }

            if (!ReglasSubasta.PuedeEditar(subasta.Estado))
            {
                return ResultadoOperacion<SubastaVendedorDto>.Error("Solo se pueden editar subastas que estén en estado Borrador.");
            }

            var dto = new SubastaVendedorDto
            {
                Id = subasta.Id,
                IdItem = subasta.IdItem,
                NombreItem = subasta.Item != null ? subasta.Item.Nombre : string.Empty,
                NombreJuego = subasta.Item != null && subasta.Item.Juego != null ? subasta.Item.Juego.Nombre : string.Empty,
                Rareza = subasta.Item != null ? subasta.Item.Rareza : Rareza.Comun,
                Estado = subasta.Estado,
                PrecioBase = subasta.PrecioBase,
                PrecioReserva = subasta.PrecioReserva,
                IncrementoMinimo = subasta.IncrementoMinimo,
                PrecioActual = subasta.PrecioActual,
                CantidadPujas = 0,
                FechaInicioUtc = subasta.FechaInicioUtc,
                FechaCierreUtc = subasta.FechaCierreUtc,
                MotivoBloqueo = subasta.MotivoBloqueo,
                PuedeEditar = true,
                PuedeEliminar = true,
                PuedePublicar = true,
                PuedeCancelar = false
            };

            return ResultadoOperacion<SubastaVendedorDto>.Ok(dto);
        }

        public ResultadoOperacion<int> GuardarBorrador(GuardarSubastaDto dto, string idVendedor)
        {
            return CrearInterno(dto, idVendedor, publicar: false);
        }

        public ResultadoOperacion<int> CrearYPublicar(GuardarSubastaDto dto, string idVendedor)
        {
            return CrearInterno(dto, idVendedor, publicar: true);
        }

        public ResultadoOperacion EditarBorrador(int idSubasta, GuardarSubastaDto dto, string idVendedor, bool publicar = false)
        {
            if (dto == null)
            {
                return ResultadoOperacion.Error("Los datos de la subasta son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion.Error("Debes iniciar sesión como vendedor.");
            }

            var errorPrecios = ReglasSubasta.ValidarPrecios(dto.PrecioBase, dto.PrecioReserva, dto.IncrementoMinimo);
            if (errorPrecios != null)
            {
                return ResultadoOperacion.Error(errorPrecios);
            }

            var ahoraUtc = DateTime.UtcNow;
            var errorFecha = ReglasSubasta.ValidarFechaCierre(dto.FechaCierreUtc, ahoraUtc);
            if (errorFecha != null)
            {
                return ResultadoOperacion.Error(errorFecha);
            }

            var subasta = _db.Subastas
                .Include(s => s.Item)
                .FirstOrDefault(s => s.Id == idSubasta);

            if (subasta == null)
            {
                return ResultadoOperacion.Error("La subasta solicitada no existe.");
            }

            if (!string.Equals(subasta.IdVendedor, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion.Error("No tienes permisos para modificar esta subasta.");
            }

            if (!ReglasSubasta.PuedeEditar(subasta.Estado))
            {
                return ResultadoOperacion.Error("Solo se pueden editar subastas en estado Borrador.");
            }

            if (subasta.Item == null || !string.Equals(subasta.Item.IdPropietario, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion.Error("El ítem asociado ya no pertenece a tu inventario.");
            }

            subasta.PrecioBase = dto.PrecioBase;
            subasta.PrecioReserva = dto.PrecioReserva;
            subasta.IncrementoMinimo = dto.IncrementoMinimo;
            subasta.FechaCierreUtc = dto.FechaCierreUtc;
            subasta.Item.Estado = EstadoItem.EnSubasta;

            if (publicar)
            {
                if (!ReglasSubasta.PuedeTransicionar(subasta.Estado, EstadoSubasta.Activa))
                {
                    return ResultadoOperacion.Error("No es posible publicar esta subasta desde su estado actual.");
                }

                subasta.Estado = EstadoSubasta.Activa;
                subasta.FechaInicioUtc = ahoraUtc;
            }

            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return ResultadoOperacion.Error("No se pudo guardar la subasta. Verifica que el ítem no tenga otra subasta vigente.");
            }

            return ResultadoOperacion.Ok(publicar
                ? "Subasta publicada correctamente."
                : "Borrador actualizado correctamente.");
        }

        public ResultadoOperacion PublicarBorrador(int idSubasta, string idVendedor)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion.Error("Debes iniciar sesión como vendedor.");
            }

            var subasta = _db.Subastas
                .Include(s => s.Item)
                .FirstOrDefault(s => s.Id == idSubasta);

            if (subasta == null)
            {
                return ResultadoOperacion.Error("La subasta solicitada no existe.");
            }

            if (!string.Equals(subasta.IdVendedor, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion.Error("No tienes permisos para publicar esta subasta.");
            }

            if (!ReglasSubasta.PuedeTransicionar(subasta.Estado, EstadoSubasta.Activa))
            {
                return ResultadoOperacion.Error("Solo se pueden publicar subastas que estén en estado Borrador.");
            }

            if (subasta.Item == null || !string.Equals(subasta.Item.IdPropietario, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion.Error("El ítem asociado ya no te pertenece.");
            }

            var errorPrecios = ReglasSubasta.ValidarPrecios(subasta.PrecioBase, subasta.PrecioReserva, subasta.IncrementoMinimo);
            if (errorPrecios != null)
            {
                return ResultadoOperacion.Error(errorPrecios);
            }

            var ahoraUtc = DateTime.UtcNow;
            var errorFecha = ReglasSubasta.ValidarFechaCierre(subasta.FechaCierreUtc, ahoraUtc);
            if (errorFecha != null)
            {
                return ResultadoOperacion.Error("No se puede publicar este borrador porque la fecha de cierre no es válida (debe estar entre 5 minutos y 7 días desde ahora). Edita el borrador para corregirla.");
            }

            subasta.Estado = EstadoSubasta.Activa;
            subasta.FechaInicioUtc = ahoraUtc;
            subasta.Item.Estado = EstadoItem.EnSubasta;

            _db.SaveChanges();

            return ResultadoOperacion.Ok("Subasta publicada correctamente.");
        }

        public ResultadoOperacion EliminarBorrador(int idSubasta, string idVendedor)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion.Error("Debes iniciar sesión como vendedor.");
            }

            var subasta = _db.Subastas
                .Include(s => s.Item)
                .FirstOrDefault(s => s.Id == idSubasta);

            if (subasta == null)
            {
                return ResultadoOperacion.Error("La subasta solicitada no existe.");
            }

            if (!string.Equals(subasta.IdVendedor, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion.Error("No tienes permisos para eliminar esta subasta.");
            }

            if (!ReglasSubasta.PuedeEliminar(subasta.Estado))
            {
                return ResultadoOperacion.Error("Solo se pueden eliminar subastas en estado Borrador.");
            }

            if (_db.Pujas.Any(p => p.IdSubasta == subasta.Id))
            {
                return ResultadoOperacion.Error("No se puede eliminar una subasta que tiene pujas registradas.");
            }

            if (subasta.Item != null)
            {
                subasta.Item.Estado = EstadoItem.EnInventario;
            }

            _db.Subastas.Remove(subasta);
            _db.SaveChanges();

            return ResultadoOperacion.Ok("Borrador eliminado y el ítem volvió a tu inventario.");
        }

        public ResultadoOperacion Cancelar(int idSubasta, string idVendedor)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion.Error("Debes iniciar sesión como vendedor.");
            }

            var subasta = _db.Subastas
                .Include(s => s.Item)
                .FirstOrDefault(s => s.Id == idSubasta);

            if (subasta == null)
            {
                return ResultadoOperacion.Error("La subasta solicitada no existe.");
            }

            if (!string.Equals(subasta.IdVendedor, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion.Error("No tienes permisos para cancelar esta subasta.");
            }

            if (!ReglasSubasta.PuedeTransicionar(subasta.Estado, EstadoSubasta.Cancelada))
            {
                return ResultadoOperacion.Error("Solo se pueden cancelar subastas que estén activas.");
            }

            var ahoraUtc = DateTime.UtcNow;
            if (subasta.FechaCierreUtc <= ahoraUtc)
            {
                return ResultadoOperacion.Error("No se puede cancelar una subasta cuya fecha de cierre ya venció.");
            }

            var tienePujas = _db.Pujas.Any(p => p.IdSubasta == subasta.Id) || subasta.PrecioActual.HasValue;
            if (tienePujas)
            {
                return ResultadoOperacion.Error("No se puede cancelar una subasta que ya tiene pujas.");
            }

            subasta.Estado = EstadoSubasta.Cancelada;
            if (subasta.Item != null)
            {
                subasta.Item.Estado = EstadoItem.EnInventario;
            }

            _db.SaveChanges();

            return ResultadoOperacion.Ok("Subasta cancelada y el ítem volvió a tu inventario.");
        }

        public List<SubastaVendedorDto> ObtenerMisSubastas(string idVendedor, EstadoSubasta? estado = null)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return new List<SubastaVendedorDto>();
            }

            var query = _db.Subastas
                .AsNoTracking()
                .Where(s => s.IdVendedor == idVendedor);

            if (estado.HasValue)
            {
                var estadoFiltro = estado.Value;
                query = query.Where(s => s.Estado == estadoFiltro);
            }

            var filas = query
                .OrderByDescending(s => s.Id)
                .Select(s => new
                {
                    s.Id,
                    s.IdItem,
                    NombreItem = s.Item.Nombre,
                    NombreJuego = s.Item.Juego.Nombre,
                    Rareza = s.Item.Rareza,
                    s.Estado,
                    s.PrecioBase,
                    s.PrecioReserva,
                    s.IncrementoMinimo,
                    s.PrecioActual,
                    CantidadPujas = s.Pujas.Count(),
                    s.FechaInicioUtc,
                    s.FechaCierreUtc,
                    s.MotivoBloqueo
                })
                .ToList();

            var ahoraUtc = DateTime.UtcNow;

            return filas.Select(s => new SubastaVendedorDto
            {
                Id = s.Id,
                IdItem = s.IdItem,
                NombreItem = s.NombreItem,
                NombreJuego = s.NombreJuego,
                Rareza = s.Rareza,
                Estado = s.Estado,
                PrecioBase = s.PrecioBase,
                PrecioReserva = s.PrecioReserva,
                IncrementoMinimo = s.IncrementoMinimo,
                PrecioActual = s.PrecioActual,
                CantidadPujas = s.CantidadPujas,
                FechaInicioUtc = s.FechaInicioUtc,
                FechaCierreUtc = s.FechaCierreUtc,
                MotivoBloqueo = s.Estado == EstadoSubasta.Bloqueada ? s.MotivoBloqueo : null,
                PuedeEditar = ReglasSubasta.PuedeEditar(s.Estado),
                PuedeEliminar = ReglasSubasta.PuedeEliminar(s.Estado),
                PuedePublicar = ReglasSubasta.PuedePublicar(s.Estado),
                PuedeCancelar = ReglasSubasta.PuedeCancelar(s.Estado, s.CantidadPujas, s.FechaCierreUtc, ahoraUtc)
            }).ToList();
        }

        public List<VentaDto> ObtenerMisVentas(string idVendedor)
        {
            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return new List<VentaDto>();
            }

            var ventas = (from v in _db.Ventas.AsNoTracking()
                          where v.IdVendedor == idVendedor
                          join u in _db.Users.AsNoTracking() on v.IdComprador equals u.Id into compradores
                          from comprador in compradores.DefaultIfEmpty()
                          orderby v.FechaUtc descending, v.Id descending
                          select new VentaDto
                          {
                              IdVenta = v.Id,
                              IdSubasta = v.IdSubasta,
                              NombreItem = v.Subasta.Item.Nombre,
                              NombreJuego = v.Subasta.Item.Juego.Nombre,
                              Rareza = v.Subasta.Item.Rareza,
                              CompradorAlias = comprador != null ? comprador.Alias : "Usuario",
                              FechaUtc = v.FechaUtc,
                              PrecioFinal = v.PrecioFinal,
                              Comision = v.Comision,
                              MontoNeto = v.MontoNeto
                          })
                          .ToList();

            return ventas;
        }

        private ResultadoOperacion<int> CrearInterno(GuardarSubastaDto dto, string idVendedor, bool publicar)
        {
            if (dto == null)
            {
                return ResultadoOperacion<int>.Error("Los datos de la subasta son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(idVendedor))
            {
                return ResultadoOperacion<int>.Error("Debes iniciar sesión como vendedor.");
            }

            var errorPrecios = ReglasSubasta.ValidarPrecios(dto.PrecioBase, dto.PrecioReserva, dto.IncrementoMinimo);
            if (errorPrecios != null)
            {
                return ResultadoOperacion<int>.Error(errorPrecios);
            }

            var ahoraUtc = DateTime.UtcNow;
            var errorFecha = ReglasSubasta.ValidarFechaCierre(dto.FechaCierreUtc, ahoraUtc);
            if (errorFecha != null)
            {
                return ResultadoOperacion<int>.Error(errorFecha);
            }

            var item = _db.Items.FirstOrDefault(i => i.Id == dto.IdItem);
            if (item == null)
            {
                return ResultadoOperacion<int>.Error("El ítem seleccionado no existe.");
            }

            if (!string.Equals(item.IdPropietario, idVendedor, StringComparison.Ordinal))
            {
                return ResultadoOperacion<int>.Error("No tienes permisos para subastar este ítem.");
            }

            if (item.Estado != EstadoItem.EnInventario)
            {
                return ResultadoOperacion<int>.Error("El ítem no está disponible en tu inventario para subastarse.");
            }

            if (TieneSubastaVigente(item.Id))
            {
                return ResultadoOperacion<int>.Error("Este ítem ya tiene una subasta vigente.");
            }

            var subasta = new Subasta
            {
                IdItem = item.Id,
                IdVendedor = idVendedor,
                PrecioBase = dto.PrecioBase,
                PrecioReserva = dto.PrecioReserva,
                IncrementoMinimo = dto.IncrementoMinimo,
                PrecioActual = null,
                IdGanadorActual = null,
                FechaInicioUtc = publicar ? (DateTime?)ahoraUtc : null,
                FechaCierreUtc = dto.FechaCierreUtc,
                Estado = publicar ? EstadoSubasta.Activa : EstadoSubasta.Borrador
            };

            item.Estado = EstadoItem.EnSubasta;
            _db.Subastas.Add(subasta);

            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return ResultadoOperacion<int>.Error("No se pudo crear la subasta porque este ítem ya tiene una subasta vigente.");
            }

            return ResultadoOperacion<int>.Ok(
                subasta.Id,
                publicar ? "Subasta publicada correctamente." : "Borrador guardado correctamente.");
        }

        private bool TieneSubastaVigente(int idItem)
        {
            return _db.Subastas.Any(s =>
                s.IdItem == idItem &&
                (s.Estado == EstadoSubasta.Borrador
                 || s.Estado == EstadoSubasta.Activa
                 || s.Estado == EstadoSubasta.EnCierre));
        }
    }
}