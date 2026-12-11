using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Pujas;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;

namespace AuctionHub.Infrastructure.Services
{
    public class MisPujasService : IMisPujasService
    {
        private readonly AuctionHubContext _db;

        public MisPujasService(AuctionHubContext db)
        {
            _db = db;
        }

        public List<MiPujaDto> ObtenerMisPujas(string idUsuario)
        {
            var resumen = _db.Pujas
                .AsNoTracking()
                .Where(p => p.IdPostor == idUsuario)
                .GroupBy(p => p.IdSubasta)
                .Select(g => new
                {
                    IdSubasta = g.Key,
                    MiMonto = g.Max(p => p.Monto),
                    UltimaPujaUtc = g.Max(p => p.FechaUtc)
                })
                .ToList();

            var ids = resumen.Select(r => r.IdSubasta).ToList();

            var subastas = _db.Subastas
                .AsNoTracking()
                .Where(s => ids.Contains(s.Id))
                .Select(s => new
                {
                    s.Id,
                    NombreItem = s.Item.Nombre,
                    s.Estado,
                    s.IdGanadorActual,
                    s.PrecioBase,
                    s.PrecioActual,
                    s.FechaCierreUtc
                })
                .ToDictionary(s => s.Id);

            return resumen
                .Where(r => subastas.ContainsKey(r.IdSubasta))
                .Select(r =>
                {
                    var s = subastas[r.IdSubasta];
                    return new
                    {
                        UltimaPujaUtc = r.UltimaPujaUtc,
                        Dto = new MiPujaDto
                        {
                            IdSubasta = s.Id,
                            NombreItem = s.NombreItem,
                            MiMonto = r.MiMonto,
                            PrecioActual = s.PrecioActual ?? s.PrecioBase,
                            FechaCierreUtc = s.FechaCierreUtc,
                            Estado = CalcularEstado(s.Estado, s.IdGanadorActual, idUsuario)
                        }
                    };
                })
                // Primero las que siguen en juego, luego las cerradas; dentro de cada grupo, la más reciente primero
                .OrderBy(x => x.Dto.Estado == "Liderando" || x.Dto.Estado == "Superado" ? 0 : 1)
                .ThenByDescending(x => x.UltimaPujaUtc)
                .Select(x => x.Dto)
                .ToList();
        }

        private static string CalcularEstado(EstadoSubasta estado, string idGanador, string idUsuario)
        {
            bool soyLider = idGanador != null && idGanador == idUsuario;

            switch (estado)
            {
                case EstadoSubasta.Activa:
                case EstadoSubasta.EnCierre:
                    return soyLider ? "Liderando" : "Superado";

                case EstadoSubasta.Adjudicada:
                    return soyLider ? "Ganada" : "Perdida";

                default:
                    // Desierta, Cancelada o Bloqueada: nadie ganó
                    return "Perdida";
            }
        }
    }
}