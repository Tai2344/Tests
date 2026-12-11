using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using AuctionHub.Application.Contratos;
using AuctionHub.Application.Features.Items;
using AuctionHub.Web.Filters;
using Microsoft.AspNet.Identity;

namespace AuctionHub.Web.Controllers.Api
{
    [RoutePrefix("api/items")]
    [Authorize(Roles = "Vendedor")]
    [UsuarioActivoApi]
    public class ItemsApiController : ApiController
    {
        private readonly IItemService _itemService;

        public ItemsApiController(IItemService itemService)
        {
            _itemService = itemService;
        }

        
        [HttpGet]
        [Route("")]
        public IHttpActionResult ObtenerTodos()
        {
            var idUsuario = User.Identity.GetUserId();

            var items = _itemService.ObtenerPorPropietario(idUsuario);

            return Ok(items);
        }

        
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObtenerPorId(int id)
        {
            var idUsuario = User.Identity.GetUserId();

            var item = _itemService.ObtenerPorId(id, idUsuario);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        
        [HttpPost]
        [Route("")]
        [ValidarTokenApi]
        public IHttpActionResult Crear(GuardarItemDto dto)
        {
            if (dto == null)
                return BadRequest("Debe enviar los datos del ítem.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var idUsuario = User.Identity.GetUserId();

                var idCreado = _itemService.Crear(dto, idUsuario);

                return Created(
                    Url.Link("DefaultApi", new { controller = "ItemsApi", id = idCreado }),
                    new { id = idCreado, mensaje = "Ítem creado correctamente." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPut]
        [Route("{id:int}")]
        [ValidarTokenApi]
        public IHttpActionResult Editar(int id, GuardarItemDto dto)
        {
            if (dto == null)
                return BadRequest("Debe enviar los datos del ítem.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var idUsuario = User.Identity.GetUserId();

                var actualizado = _itemService.Actualizar(
                    id,
                    dto,
                    idUsuario);

                if (!actualizado)
                    return NotFound();

                return Ok(new
                {
                    mensaje = "Ítem actualizado correctamente."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

       
        [HttpDelete]
        [Route("{id:int}")]
        [ValidarTokenApi]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                var idUsuario = User.Identity.GetUserId();

                var eliminado = _itemService.Eliminar(id, idUsuario);

                if (!eliminado)
                    return NotFound();

                return Ok(new
                {
                    mensaje = "Ítem eliminado correctamente."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}