using System;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Billeteras;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;

namespace AuctionHub.Infrastructure.Services
{
    public class BilleteraService : IBilleteraService
    {
        private readonly AuctionHubContext _db;

        public BilleteraService(AuctionHubContext db)
        {
            _db = db;
        }

        public ResultadoOperacion<BilleteraDto> Obtener(
            string idUsuario,
            bool incluirMovimientos = true)
        {
            if (string.IsNullOrWhiteSpace(idUsuario))
                return ResultadoOperacion<BilleteraDto>.Error(
                    "Usuario inválido.");

            var billetera = _db.Billeteras
                .AsNoTracking()
                .SingleOrDefault(b => b.IdUsuario == idUsuario);

            if (billetera == null)
                return ResultadoOperacion<BilleteraDto>.Error(
                    "No se encontró la billetera.");

            var datos = new BilleteraDto
            {
                SaldoDisponible = billetera.SaldoDisponible,
                SaldoRetenido = billetera.SaldoRetenido
            };

            if (incluirMovimientos)
            {
                var movimientos = _db.MovimientosBilletera
                    .AsNoTracking()
                    .Where(m => m.IdBilletera == billetera.Id)
                    .OrderByDescending(m => m.FechaUtc)
                    .ThenByDescending(m => m.Id)
                    .ToList();

                datos.Movimientos = movimientos
                    .Select(m => new MovimientoBilleteraDto
                    {
                        Id = m.Id,
                        FechaUtc = m.FechaUtc,
                        Tipo = m.Tipo.ToString(),
                        Descripcion = m.Descripcion,
                        Monto = m.Monto,
                        SaldoDisponibleResultante =
                            m.SaldoDisponibleResultante,
                        SaldoRetenidoResultante =
                            m.SaldoRetenidoResultante,
                        IdSubasta = m.IdSubasta
                    })
                    .ToList();
            }

            return ResultadoOperacion<BilleteraDto>.Ok(datos);
        }

        public ResultadoOperacion Retener(
            string idUsuario,
            int monto,
            int idSubasta)
        {
            if (monto <= 0 || idSubasta <= 0)
                return ResultadoOperacion.Error(
                    "El monto y la subasta deben ser válidos.");

            var billetera = BuscarBilletera(idUsuario);

            if (billetera.SaldoDisponible < monto)
                return ResultadoOperacion.Error(
                    "Saldo disponible insuficiente.");

            var nuevoRetenido = checked(
                billetera.SaldoRetenido + monto);

            billetera.SaldoDisponible -= monto;
            billetera.SaldoRetenido = nuevoRetenido;

            AgregarMovimiento(
                billetera,
                TipoMovimiento.Retencion,
                monto,
                idSubasta,
                "Monedas retenidas para una puja.");

            return ResultadoOperacion.Ok();
        }

        public void Liberar(
            string idUsuario,
            int monto,
            int idSubasta)
        {
            ValidarOperacion(monto, idSubasta);

            var billetera = BuscarBilletera(idUsuario);

            if (billetera.SaldoRetenido < monto)
                throw new InvalidOperationException(
                    "El saldo retenido no permite realizar la liberación.");

            var nuevoDisponible = checked(
                billetera.SaldoDisponible + monto);

            billetera.SaldoRetenido -= monto;
            billetera.SaldoDisponible = nuevoDisponible;

            AgregarMovimiento(
                billetera,
                TipoMovimiento.Liberacion,
                monto,
                idSubasta,
                "Monedas liberadas de una subasta.");
        }

        public void Pagar(
            string idComprador,
            int monto,
            int idSubasta)
        {
            ValidarOperacion(monto, idSubasta);

            var billetera = BuscarBilletera(idComprador);

            if (billetera.SaldoRetenido < monto)
                throw new InvalidOperationException(
                    "El saldo retenido no permite realizar el pago.");

            billetera.SaldoRetenido -= monto;

            AgregarMovimiento(
                billetera,
                TipoMovimiento.Pago,
                monto,
                idSubasta,
                "Pago de subasta del saldo retenido.");
        }

        public void Cobrar(
            string idVendedor,
            int monto,
            int idSubasta)
        {
            ValidarOperacion(monto, idSubasta);

            var billetera = BuscarBilletera(idVendedor);

            var nuevoDisponible = checked(
                billetera.SaldoDisponible + monto);

            checked
            {
                var total = nuevoDisponible + billetera.SaldoRetenido;
            }

            billetera.SaldoDisponible = nuevoDisponible;

            AgregarMovimiento(
                billetera,
                TipoMovimiento.Cobro,
                monto,
                idSubasta,
                "Cobro por venta de un ítem.");
        }

        public void DescontarComision(
            string idVendedor,
            int monto,
            int idSubasta)
        {
            ValidarOperacion(monto, idSubasta);

            var billetera = BuscarBilletera(idVendedor);

            if (billetera.SaldoDisponible < monto)
                throw new InvalidOperationException(
                    "El saldo disponible no permite descontar la comisión.");

            billetera.SaldoDisponible -= monto;

            AgregarMovimiento(
                billetera,
                TipoMovimiento.Comision,
                monto,
                idSubasta,
                "Comisión de la plataforma por la venta.");
        }

        public ResultadoOperacion Recargar(
            string idUsuario,
            int monto)
        {
            if (string.IsNullOrWhiteSpace(idUsuario))
                return ResultadoOperacion.Error(
                    "Usuario inválido.");

            var minimo = LeerLimite("Recarga:Minimo");
            var maximo = LeerLimite("Recarga:Maximo");

            if (minimo > maximo)
                throw new InvalidOperationException(
                    "Los límites de recarga están mal configurados.");

            if (monto < minimo || monto > maximo)
                return ResultadoOperacion.Error(
                    string.Format(
                        "La recarga debe estar entre {0:N0} y {1:N0} monedas.",
                        minimo,
                        maximo));

            using (var transaccion = _db.Database.BeginTransaction(
                IsolationLevel.Serializable))
            {
                try
                {
                    var billetera = _db.Billeteras
                        .SingleOrDefault(b => b.IdUsuario == idUsuario);

                    if (billetera == null)
                        return ResultadoOperacion.Error(
                            "No se encontró la billetera.");

                    var nuevoDisponible =
                        (long)billetera.SaldoDisponible + monto;

                    var nuevoTotal =
                        nuevoDisponible + billetera.SaldoRetenido;

                    if (nuevoDisponible > int.MaxValue
                        || nuevoTotal > int.MaxValue)
                    {
                        return ResultadoOperacion.Error(
                            "La recarga supera el saldo máximo permitido.");
                    }

                    billetera.SaldoDisponible = (int)nuevoDisponible;

                    AgregarMovimiento(
                        billetera,
                        TipoMovimiento.Recarga,
                        monto,
                        null,
                        "Recarga simulada de monedas.");

                    _db.SaveChanges();
                    transaccion.Commit();

                    return ResultadoOperacion.Ok(
                        "La recarga se realizó correctamente.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    transaccion.Rollback();

                    return ResultadoOperacion.Error(
                        "La billetera fue modificada. Recarga la página "
                        + "y verifica tus movimientos antes de intentarlo.");
                }
            }
        }

        private Billetera BuscarBilletera(string idUsuario)
        {
            if (string.IsNullOrWhiteSpace(idUsuario))
                throw new ArgumentException(
                    "El usuario es obligatorio.",
                    nameof(idUsuario));

            var billetera = _db.Billeteras.Local
                .SingleOrDefault(b => b.IdUsuario == idUsuario)
                ?? _db.Billeteras.SingleOrDefault(
                    b => b.IdUsuario == idUsuario);

            if (billetera == null)
                throw new InvalidOperationException(
                    "No se encontró la billetera del usuario.");

            return billetera;
        }

        private static void ValidarOperacion(
            int monto,
            int idSubasta)
        {
            if (monto <= 0)
                throw new ArgumentOutOfRangeException(nameof(monto));

            if (idSubasta <= 0)
                throw new ArgumentOutOfRangeException(nameof(idSubasta));
        }

        private void AgregarMovimiento(
            Billetera billetera,
            TipoMovimiento tipo,
            int monto,
            int? idSubasta,
            string descripcion)
        {
            _db.MovimientosBilletera.Add(new MovimientoBilletera
            {
                IdBilletera = billetera.Id,
                Billetera = billetera,
                Tipo = tipo,
                Monto = monto,
                SaldoDisponibleResultante = billetera.SaldoDisponible,
                SaldoRetenidoResultante = billetera.SaldoRetenido,
                IdSubasta = idSubasta,
                Descripcion = descripcion,
                FechaUtc = DateTime.UtcNow
            });
        }

        private static int LeerLimite(string clave)
        {
            int valor;

            if (!int.TryParse(
                    ConfigurationManager.AppSettings[clave],
                    out valor)
                || valor <= 0)
            {
                throw new InvalidOperationException(
                    "Falta un límite de recarga válido: " + clave);
            }

            return valor;
        }
    }
}