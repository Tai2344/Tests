using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;

namespace AuctionHub.Infrastructure.Services
{
    public class ModeracionService : IModeracionService
    {
        private readonly AuctionHubContext _db;
        private readonly IBilleteraService _billetera;

        public ModeracionService(AuctionHubContext db, IBilleteraService billetera)
        {
            _db = db;
            _billetera = billetera;
        }

        public List<SubastaModeracionDto> ObtenerSubastas(EstadoSubasta? estado)
        {
            var query = _db.Subastas
                .AsNoTracking()
                .Where(s => s.Estado != EstadoSubasta.Borrador);

            if (estado.HasValue)
                query = query.Where(s => s.Estado == estado.Value);

            var datos = query
                .OrderBy(s => s.Estado)
                .ThenBy(s => s.FechaCierreUtc)
                .Select(s => new
                {
                    s.Id,
                    NombreItem = s.Item.Nombre,
                    NombreJuego = s.Item.Juego.Nombre,
                    s.Item.Rareza,
                    s.IdVendedor,
                    s.IdGanadorActual,
                    s.PrecioBase,
                    s.PrecioActual,
                    CantidadPujas = s.Pujas.Count(),
                    s.FechaCierreUtc,
                    s.Estado,
                    s.MotivoBloqueo,
                    s.IdAdminBloqueo,
                    s.FechaBloqueoUtc
                })
                .ToList();

            // Un solo query para todos los alias
            var idsUsuarios = datos
                .SelectMany(d => new[] { d.IdVendedor, d.IdGanadorActual, d.IdAdminBloqueo })
                .Where(id => id != null)
                .Distinct()
                .ToList();

            var alias = _db.Users
                .Where(u => idsUsuarios.Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.Alias);

            return datos.Select(d => new SubastaModeracionDto
            {
                Id = d.Id,
                NombreItem = d.NombreItem,
                NombreJuego = d.NombreJuego,
                Rareza = d.Rareza,
                VendedorAlias = Alias(alias, d.IdVendedor),
                LiderAlias = Alias(alias, d.IdGanadorActual),
                PrecioActual = d.PrecioActual ?? d.PrecioBase,
                CantidadPujas = d.CantidadPujas,
                FechaCierreUtc = d.FechaCierreUtc,
                Estado = d.Estado,
                MotivoBloqueo = d.MotivoBloqueo,
                AdminBloqueoAlias = Alias(alias, d.IdAdminBloqueo),
                FechaBloqueoUtc = d.FechaBloqueoUtc
            }).ToList();
        }

        public ResultadoOperacion Bloquear(int idSubasta, string motivo, string idAdmin)
        {
            motivo = (motivo ?? "").Trim();

            if (motivo.Length < 10 || motivo.Length > 200)
                return ResultadoOperacion.Error("El motivo del bloqueo debe tener entre 10 y 200 caracteres.");

            try
            {
                using (var tx = _db.Database.BeginTransaction())
                {
                    var subasta = _db.Subastas
                        .Include(s => s.Item)
                        .SingleOrDefault(s => s.Id == idSubasta);

                    if (subasta == null)
                        return ResultadoOperacion.Error("No se encontró la subasta.");

                    if (!ReglasSubasta.PuedeTransicionar(subasta.Estado, EstadoSubasta.Bloqueada))
                        return ResultadoOperacion.Error("Solo se pueden bloquear subastas activas.");

                    // Se libera lo retenido al líder para no dejar saldo huérfano
                    var lider = _db.Pujas
                        .Where(p => p.IdSubasta == idSubasta)
                        .OrderByDescending(p => p.Monto)
                        .ThenBy(p => p.FechaUtc)
                        .FirstOrDefault();

                    if (lider != null)
                    {
                        _billetera.Liberar(lider.IdPostor, lider.Monto, idSubasta);
                        lider.EsGanadora = false;
                    }

                    subasta.IdGanadorActual = null;
                    subasta.Estado = EstadoSubasta.Bloqueada;
                    subasta.MotivoBloqueo = motivo;
                    subasta.IdAdminBloqueo = idAdmin;
                    subasta.FechaBloqueoUtc = DateTime.UtcNow;

                    subasta.Item.Estado = EstadoItem.EnInventario;

                    _db.SaveChanges();
                    tx.Commit();
                }

                return ResultadoOperacion.Ok("Subasta bloqueada. Se liberó la retención del líder y el ítem volvió al inventario.");
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateConcurrencyException)
            {
                // Alguien pujó o cerró la subasta mientras tanto: se deshace todo
                foreach (var entrada in _db.ChangeTracker.Entries().ToList())
                    entrada.State = EntityState.Detached;

                return ResultadoOperacion.Error("La subasta cambió mientras la bloqueabas (por ejemplo, entró una puja). Revísala e inténtalo de nuevo.");
            }
        }

        private static string Alias(Dictionary<string, string> alias, string id)
        {
            return id != null && alias.ContainsKey(id) ? alias[id] : null;
        }
    }
}