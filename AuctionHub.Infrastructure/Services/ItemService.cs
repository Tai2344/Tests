using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionHub.Application.Contratos;
using AuctionHub.Infrastructure.Data;
using System.Data.Entity;
using AuctionHub.Application.Features.Items;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;


namespace AuctionHub.Infrastructure.Services
{
    public class ItemService : IItemService
    {
        private readonly AuctionHubContext _db;

        public ItemService(AuctionHubContext db)
        {
            _db = db;
        }

        public IEnumerable<ItemDto> ObtenerPorPropietario(string idPropietario)
        {
            return _db.Items
                .AsNoTracking()
                .Include(i => i.Juego)
                .Include(i => i.Atributos)
                .Include(i => i.Subastas)
                .Where(i => i.IdPropietario == idPropietario)
                .OrderByDescending(i => i.FechaCreacionUtc)
                .ToList()
                .Select(ConvertirDto)
                .ToList();
        }

        public ItemDto ObtenerPorId(int idItem, string idPropietario)
        {
            var item = _db.Items
                .AsNoTracking()
                .Include(i => i.Juego)
                .Include(i => i.Atributos)
                .Include(i => i.Subastas)
                .FirstOrDefault(i =>
                    i.Id == idItem &&
                    i.IdPropietario == idPropietario);

            return item == null ? null : ConvertirDto(item);
        }

        public int Crear(GuardarItemDto dto, string idPropietario)
        {
            if (dto == null)
                throw new ArgumentNullException("dto");

            ValidarDatos(dto);

            var juegoExiste = _db.Juegos.Any(j =>
                j.Id == dto.IdJuego && j.Activo);

            if (!juegoExiste)
                throw new InvalidOperationException("El juego seleccionado no existe o está inactivo.");

            var item = new Item
            {
                Nombre = dto.Nombre.Trim(),
                IdJuego = dto.IdJuego,
                Rareza = (Rareza)dto.Rareza,
                Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion)
                    ? null : dto.Descripcion.Trim(),
                ImagenRuta = dto.ImagenRuta,
                IdPropietario = idPropietario,
                Estado = EstadoItem.EnInventario,
                FechaCreacionUtc = DateTime.UtcNow
            };

            AgregarAtributos(item, dto.Atributos);

            _db.Items.Add(item);
            _db.SaveChanges();

            return item.Id;
        }

        public bool Actualizar(
            int idItem,
            GuardarItemDto dto,
            string idPropietario)
        {
            if (dto == null)
                throw new ArgumentNullException("dto");

            ValidarDatos(dto);

            var item = _db.Items
                .Include(i => i.Atributos)
                .Include(i => i.Subastas)
                .FirstOrDefault(i =>
                    i.Id == idItem &&
                    i.IdPropietario == idPropietario);

            if (item == null)
                return false;

            if (item.Estado != EstadoItem.EnInventario)
                throw new InvalidOperationException(
                    "No se puede editar un ítem que está en subasta o vendido.");

            if (item.Subastas.Any())
                throw new InvalidOperationException(
                    "No se puede editar un ítem asociado a una subasta.");

            var juegoExiste = _db.Juegos.Any(j =>
                j.Id == dto.IdJuego && j.Activo);

            if (!juegoExiste)
                throw new InvalidOperationException(
                    "El juego seleccionado no existe o está inactivo.");

            item.Nombre = dto.Nombre.Trim();
            item.IdJuego = dto.IdJuego;
            item.Rareza = (Rareza)dto.Rareza;
            item.Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion)
                ? null : dto.Descripcion.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ImagenRuta))
                item.ImagenRuta = dto.ImagenRuta;

            foreach (var atributo in item.Atributos.ToList())
                _db.AtributosItem.Remove(atributo);

            item.Atributos.Clear();
            AgregarAtributos(item, dto.Atributos);

            _db.SaveChanges();
            return true;
        }

        public bool Eliminar(int idItem, string idPropietario)
        {
            var item = _db.Items
                .Include(i => i.Subastas)
                .FirstOrDefault(i =>
                    i.Id == idItem &&
                    i.IdPropietario == idPropietario);

            if (item == null)
                return false;

            if (item.Estado != EstadoItem.EnInventario)
                throw new InvalidOperationException(
                    "No se puede eliminar un ítem que está en subasta o vendido.");

            if (item.Subastas.Any())
                throw new InvalidOperationException(
                    "No se puede eliminar un ítem asociado a una subasta.");

            _db.Items.Remove(item);
            _db.SaveChanges();

            return true;
        }

        private static void ValidarDatos(GuardarItemDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new InvalidOperationException("El nombre es obligatorio.");

            if (dto.Nombre.Trim().Length > 100)
                throw new InvalidOperationException("El nombre no puede superar 100 caracteres.");

            if (!Enum.IsDefined(typeof(Rareza), dto.Rareza))
                throw new InvalidOperationException("La rareza seleccionada no es válida.");

            if (dto.Descripcion != null && dto.Descripcion.Length > 500)
                throw new InvalidOperationException("La descripción no puede superar 500 caracteres.");
        }

        private static void AgregarAtributos(
            Item item,
            IEnumerable<AtributoItemDto> atributos)
        {
            if (atributos == null)
                return;

            foreach (var atributo in atributos)
            {
                if (atributo == null ||
                    string.IsNullOrWhiteSpace(atributo.Clave) ||
                    string.IsNullOrWhiteSpace(atributo.Valor))
                    continue;

                item.Atributos.Add(new AtributoItem
                {
                    Clave = atributo.Clave.Trim(),
                    Valor = atributo.Valor.Trim()
                });
            }
        }

        private static ItemDto ConvertirDto(Item item)
        {
            return new ItemDto
            {
                Id = item.Id,
                Nombre = item.Nombre,
                IdJuego = item.IdJuego,
                JuegoNombre = item.Juego == null ? "" : item.Juego.Nombre,
                Rareza = (int)item.Rareza,
                RarezaNombre = item.Rareza.ToString(),
                Descripcion = item.Descripcion,
                ImagenRuta = item.ImagenRuta,
                Estado = item.Estado.ToString(),
                FechaCreacionUtc = item.FechaCreacionUtc,
                PuedeEditar = item.Estado == EstadoItem.EnInventario
                    && !item.Subastas.Any(),
                PuedeEliminar = item.Estado == EstadoItem.EnInventario
                    && !item.Subastas.Any(),
                Atributos = item.Atributos.Select(a => new AtributoItemDto
                {
                    Clave = a.Clave,
                    Valor = a.Valor
                }).ToList()
            };
        }
    }
}