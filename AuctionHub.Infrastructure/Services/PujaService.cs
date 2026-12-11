using System;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Pujas;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;

namespace AuctionHub.Infrastructure.Services
{
    public class PujaService : IPujaService
    {
        private readonly AuctionHubContext _db;
        private readonly IBilleteraService _billeteraService;

        public PujaService(
            AuctionHubContext db,
            IBilleteraService billeteraService)
        {
            _db = db;
            _billeteraService = billeteraService;
        }

        public ResultadoOperacion<EstadoEnVivoDto> Pujar(
            int idSubasta,
            int monto,
            string idPostor)
        {
            if (idSubasta <= 0 || monto <= 0)
                return Error("La subasta y el monto deben ser válidos.");

            if (string.IsNullOrWhiteSpace(idPostor))
                return Error("Debes iniciar sesión para pujar.");

            try
            {
                using (var transaccion = _db.Database.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    var usuario = _db.Users
                        .SingleOrDefault(u => u.Id == idPostor);

                    if (usuario == null
                        || usuario.Estado != EstadoUsuario.Activo)
                    {
                        return Error(
                            "El usuario no está habilitado para pujar.");
                    }

                    var subasta = _db.Subastas
                        .SingleOrDefault(s => s.Id == idSubasta);

                    if (subasta == null
                        || subasta.Estado == EstadoSubasta.Borrador)
                    {
                        return Error("No se encontró la subasta.");
                    }

                    if (subasta.Estado != EstadoSubasta.Activa
                        || DateTime.UtcNow >= subasta.FechaCierreUtc)
                    {
                        return Error(
                            "La subasta ya no está disponible para pujar.");
                    }

                    if (subasta.IdVendedor == idPostor)
                        return Error(
                            "No puedes pujar por tu propia subasta.");

                    if (subasta.IdGanadorActual == idPostor)
                        return Error(
                            "Ya estás liderando esta subasta.");

                    var minimo = subasta.PrecioActual.HasValue
                        ? (long)subasta.PrecioActual.Value
                            + subasta.IncrementoMinimo
                        : subasta.PrecioBase;

                    if (minimo > int.MaxValue)
                        return Error(
                            "La subasta alcanzó el monto máximo permitido.");

                    if (!ReglasPuja.EsMontoValido(
                        monto,
                        subasta.PrecioBase,
                        subasta.PrecioActual,
                        subasta.IncrementoMinimo))
                    {
                        return Error(string.Format(
                            "La puja mínima es de {0:N0} monedas.",
                            minimo));
                    }

                    var liderAnterior = subasta.IdGanadorActual;
                    var montoAnterior = subasta.PrecioActual;

                    var pujasLideres = _db.Pujas
                        .Where(p => p.IdSubasta == idSubasta
                            && p.EsGanadora)
                        .ToList();

                    if (!string.IsNullOrWhiteSpace(liderAnterior))
                    {
                        if (!montoAnterior.HasValue
                            || pujasLideres.Count != 1
                            || pujasLideres[0].IdPostor != liderAnterior
                            || pujasLideres[0].Monto != montoAnterior.Value)
                        {
                            throw new InvalidOperationException(
                                "La subasta tiene un líder inconsistente.");
                        }
                    }
                    else if (montoAnterior.HasValue
                        || pujasLideres.Count != 0)
                    {
                        throw new InvalidOperationException(
                            "La subasta tiene pujas inconsistentes.");
                    }

                    var retencion = _billeteraService.Retener(
                        idPostor,
                        monto,
                        idSubasta);

                    if (!retencion.Exito)
                        return Error(retencion.Mensaje);

                    if (!string.IsNullOrWhiteSpace(liderAnterior))
                    {
                        _billeteraService.Liberar(
                            liderAnterior,
                            montoAnterior.Value,
                            idSubasta);
                    }

                    foreach (var puja in pujasLideres)
                        puja.EsGanadora = false;

                    var fechaPuja = DateTime.UtcNow;

                    if (fechaPuja >= subasta.FechaCierreUtc)
                    {
                        transaccion.Rollback();
                        DescartarCambiosPendientes();

                        return Error(
                            "La subasta cerró antes de registrar la puja.");
                    }

                    _db.Pujas.Add(new Puja
                    {
                        IdSubasta = idSubasta,
                        IdPostor = idPostor,
                        Monto = monto,
                        FechaUtc = fechaPuja,
                        EsGanadora = true
                    });

                    subasta.PrecioActual = monto;
                    subasta.IdGanadorActual = idPostor;

                    _db.SaveChanges();

                    var estado = ObtenerEstado(idSubasta);

                    transaccion.Commit();

                    return ResultadoOperacion<EstadoEnVivoDto>.Ok(
                        estado,
                        "La puja se registró correctamente.");
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                DescartarCambiosPendientes();

                return Error(
                    "La subasta o la billetera cambió mientras pujabas. "
                    + "Actualiza el estado y vuelve a intentarlo.");
            }
            catch (Exception ex) when (EsInterbloqueo(ex))
            {
                DescartarCambiosPendientes();

                return Error(
                    "Otra operación se realizó al mismo tiempo. "
                    + "Actualiza el estado y vuelve a intentarlo.");
            }
        }

        public EstadoEnVivoDto ObtenerEstado(int idSubasta)
        {
            var subasta = _db.Subastas
                .AsNoTracking()
                .SingleOrDefault(s => s.Id == idSubasta);

            if (subasta == null
                || subasta.Estado == EstadoSubasta.Borrador)
            {
                return null;
            }

            var historial = (
                from puja in _db.Pujas.AsNoTracking()
                join usuario in _db.Users.AsNoTracking()
                    on puja.IdPostor equals usuario.Id
                where puja.IdSubasta == idSubasta
                orderby puja.FechaUtc descending, puja.Id descending
                select new PujaDto
                {
                    Alias = usuario.Alias,
                    Monto = puja.Monto,
                    FechaUtc = puja.FechaUtc,
                    EsGanadora = puja.EsGanadora
                })
                .ToList();

            var minimo = subasta.PrecioActual.HasValue
                ? (long)subasta.PrecioActual.Value
                    + subasta.IncrementoMinimo
                : subasta.PrecioBase;

            var aliasLider = string.IsNullOrWhiteSpace(
                subasta.IdGanadorActual)
                ? null
                : _db.Users
                    .Where(u => u.Id == subasta.IdGanadorActual)
                    .Select(u => u.Alias)
                    .SingleOrDefault();

            return new EstadoEnVivoDto
            {
                IdSubasta = subasta.Id,
                Estado = subasta.Estado.ToString(),
                PrecioActual = subasta.PrecioActual
                    ?? subasta.PrecioBase,
                PujaMinima = minimo > int.MaxValue
                    ? int.MaxValue
                    : (int)minimo,
                AliasLider = aliasLider,
                CantidadPujas = historial.Count,
                FechaCierreUtc = subasta.FechaCierreUtc,
                Historial = historial
            };
        }

        private static ResultadoOperacion<EstadoEnVivoDto> Error(
            string mensaje)
        {
            return ResultadoOperacion<EstadoEnVivoDto>.Error(mensaje);
        }

        private static bool EsInterbloqueo(Exception excepcion)
        {
            for (var actual = excepcion;
                actual != null;
                actual = actual.InnerException)
            {
                var sql = actual as SqlException;

                if (sql != null && sql.Number == 1205)
                    return true;
            }

            return false;
        }

        private void DescartarCambiosPendientes()
        {
            var entradas = _db.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added
                    || e.State == EntityState.Modified
                    || e.State == EntityState.Deleted)
                .ToList();

            foreach (var entrada in entradas)
                entrada.State = EntityState.Detached;
        }
    }
}