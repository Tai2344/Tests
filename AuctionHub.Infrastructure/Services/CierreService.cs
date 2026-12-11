using System;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;

namespace AuctionHub.Infrastructure.Services
{
    public class CierreService : ICierreService
    {
        private const int MaxIntentos = 3;

        private readonly AuctionHubContext _db;
        private readonly IBilleteraService _billetera;

        public CierreService(AuctionHubContext db, IBilleteraService billetera)
        {
            _db = db;
            _billetera = billetera;
        }

        public void CerrarVencidas()
        {
            var ahora = DateTime.UtcNow;

            // Solo ids: cada subasta se procesa en su propia transacción
            var ids = _db.Subastas
                .Where(s => (s.Estado == EstadoSubasta.Activa || s.Estado == EstadoSubasta.EnCierre)
                            && s.FechaCierreUtc <= ahora)
                .Select(s => s.Id)
                .ToList();

            foreach (var id in ids)
            {
                for (int intento = 1; intento <= MaxIntentos; intento++)
                {
                    try
                    {
                        CerrarSubasta(id);
                        break;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        // Choque de RowVersion: otra petición tocó la subasta o una billetera.
                        // Se descarta lo cargado y se reintenta; si ya la cerraron, el reintento no hace nada.
                        DescartarCambios();
                    }
                    catch (Exception ex)
                    {
                        // Una subasta con problemas no debe tumbar todas las páginas.
                        Trace.TraceError("Error cerrando la subasta " + id + ": " + ex);
                        DescartarCambios();
                        break;
                    }
                }
            }
        }

        private void CerrarSubasta(int idSubasta)
        {
            using (var tx = _db.Database.BeginTransaction())
            {
                var subasta = _db.Subastas
                    .Include(s => s.Item)
                    .SingleOrDefault(s => s.Id == idSubasta);

                // Ya la cerró otra petición: no se adjudica dos veces
                if (subasta == null
                    || (subasta.Estado != EstadoSubasta.Activa && subasta.Estado != EstadoSubasta.EnCierre)
                    || _db.Ventas.Any(v => v.IdSubasta == idSubasta))
                {
                    return;
                }

                // Paso 1: reclamar la subasta (Activa -> EnCierre).
                // Si dos peticiones lo intentan a la vez, la segunda choca con el RowVersion.
                if (subasta.Estado == EstadoSubasta.Activa)
                {
                    CambiarEstado(subasta, EstadoSubasta.EnCierre);
                    _db.SaveChanges();
                }

                // Paso 2: decidir el resultado con la puja más alta
                var lider = _db.Pujas
                    .Where(p => p.IdSubasta == idSubasta)
                    .OrderByDescending(p => p.Monto)
                    .ThenBy(p => p.FechaUtc)
                    .FirstOrDefault();

                bool desierta = lider == null
                    || (subasta.PrecioReserva.HasValue && lider.Monto < subasta.PrecioReserva.Value);

                if (desierta)
                    MarcarDesierta(subasta, lider);
                else
                    Adjudicar(subasta, lider);

                _db.SaveChanges();
                tx.Commit();
            }
        }

        private void MarcarDesierta(Subasta subasta, Puja lider)
        {
            // Sin pujas o no alcanzó la reserva: se libera lo retenido al líder (si lo hay)
            if (lider != null)
            {
                _billetera.Liberar(lider.IdPostor, lider.Monto, subasta.Id);
                lider.EsGanadora = false;
            }

            subasta.IdGanadorActual = null;
            CambiarEstado(subasta, EstadoSubasta.Desierta);
            subasta.Item.Estado = EstadoItem.EnInventario;
        }

        private void Adjudicar(Subasta subasta, Puja lider)
        {
            int precioFinal = lider.Monto;
            int comision = CalculadoraComision.Calcular(precioFinal, LeerPorcentajeComision());

            // Ninguno de estos guarda: el SaveChanges lo hace CerrarSubasta
            _billetera.Pagar(lider.IdPostor, precioFinal, subasta.Id);                  // consume lo retenido
            _billetera.Cobrar(subasta.IdVendedor, precioFinal, subasta.Id);             // + precio final
            _billetera.DescontarComision(subasta.IdVendedor, comision, subasta.Id);     // - comisión (movimiento aparte)

            _db.Ventas.Add(new Venta
            {
                IdSubasta = subasta.Id,
                IdComprador = lider.IdPostor,
                IdVendedor = subasta.IdVendedor,
                PrecioFinal = precioFinal,
                Comision = comision,
                MontoNeto = precioFinal - comision,
                FechaUtc = DateTime.UtcNow
            });

            lider.EsGanadora = true;
            subasta.IdGanadorActual = lider.IdPostor;
            subasta.PrecioActual = precioFinal;
            CambiarEstado(subasta, EstadoSubasta.Adjudicada);

            subasta.Item.Estado = EstadoItem.EnInventario;
            subasta.Item.IdPropietario = lider.IdPostor;
        }

        private static void CambiarEstado(Subasta subasta, EstadoSubasta nuevo)
        {
            if (!ReglasSubasta.PuedeTransicionar(subasta.Estado, nuevo))
                throw new InvalidOperationException(
                    "Transición no permitida: " + subasta.Estado + " -> " + nuevo);

            subasta.Estado = nuevo;
        }

        private static int LeerPorcentajeComision()
        {
            int porcentaje;
            var texto = ConfigurationManager.AppSettings["Comision:Porcentaje"];
            return int.TryParse(texto, out porcentaje)
                ? porcentaje
                : CalculadoraComision.PorcentajeDefecto;
        }

        private void DescartarCambios()
        {
            foreach (var entrada in _db.ChangeTracker.Entries().ToList())
                entrada.State = EntityState.Detached;
        }
    }
}