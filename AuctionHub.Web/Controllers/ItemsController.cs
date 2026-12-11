using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Web.Helpers;
using AuctionHub.Web.ViewModels.Items;
using Microsoft.AspNet.Identity;
using AuctionHub.Web.Filters;

namespace AuctionHub.Web.Controllers
{
    [Autorizar(Roles = "Vendedor")]
    [UsuarioActivo]
    [Route("Vendedor/MisItems/{action=Index}/{id?}")]
    public class ItemsController : Controller
    {
        private readonly AuctionHubContext _context = new AuctionHubContext();

        // GET: Vendedor/MisItems
        public ActionResult Index()
        {
            var idUsuario = ObtenerIdUsuarioActual();
            if (string.IsNullOrEmpty(idUsuario))
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account");
                }

                TempData["Error"] = "No se encontró el usuario '" + User.Identity.Name + "' en la base de datos. Ejecuta Update-Database en el proyecto AuctionHub.Infrastructure para cargar los datos iniciales.";
                return View(new List<ItemViewModel>());
            }

            var itemsEntidades = _context.Items
                .AsNoTracking()
                .Include(i => i.Juego)
                .Include(i => i.Atributos)
                .Include(i => i.Subastas)
                .Where(i => i.IdPropietario == idUsuario)
                .OrderByDescending(i => i.FechaCreacionUtc)
                .ThenByDescending(i => i.Id)
                .ToList();

            var items = itemsEntidades.Select(i => new ItemViewModel
            {
                IdItem = i.Id,
                Nombre = i.Nombre,
                JuegoNombre = i.Juego != null ? i.Juego.Nombre : string.Empty,
                Rareza = ObtenerTextoRareza(i.Rareza),
                Descripcion = i.Descripcion,
                ImagenRuta = i.ImagenRuta,
                Estado = ObtenerTextoEstado(i.Estado),
                PuedeEditar = i.Estado == EstadoItem.EnInventario,
                PuedeEliminar = i.Estado == EstadoItem.EnInventario && !i.Subastas.Any(),
                FechaCreacionUtc = i.FechaCreacionUtc,
                Atributos = i.Atributos
                    .OrderBy(a => a.Id)
                    .Select(a => new AtributoItemResumenViewModel
                    {
                        Clave = a.Clave,
                        Valor = a.Valor
                    })
                    .ToList()
            }).ToList();

            return View(items);
        }

        // GET: Vendedor/MisItems/Crear
        public ActionResult Crear()
        {
            var modelo = new ItemFormViewModel
            {
                JuegosDisponibles = ObtenerJuegosActivos(),
                RarezasDisponibles = ObtenerRarezas(),
                Atributos = new List<AtributoItemFormViewModel>
                {
                    new AtributoItemFormViewModel()
                }
            };

            return View("Crear", modelo);
        }

        // POST: Vendedor/MisItems/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(ItemFormViewModel modelo)
        {
            var idUsuario = ObtenerIdUsuarioActual();
            if (string.IsNullOrEmpty(idUsuario))
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account");
                }

                TempData["Error"] = "No se encontró el usuario '" + User.Identity.Name + "' en la base de datos. Ejecuta Update-Database en el proyecto AuctionHub.Infrastructure para cargar los datos iniciales.";
                return RedirectToAction("Index");
            }

            ValidarJuegoActivo(modelo.IdJuego);
            ValidarRareza(modelo.Rareza);
            var atributosValidos = ValidarYExtraerAtributos(modelo.Atributos);

            string extensionReal;
            string mensajeErrorImagen;
            if (!ImagenArchivoValidador.EsImagenValida(modelo.ImagenArchivo, false, out extensionReal, out mensajeErrorImagen))
            {
                ModelState.AddModelError("ImagenArchivo", mensajeErrorImagen);
            }

            if (!ModelState.IsValid)
            {
                RecargarListasFormulario(modelo);
                return View("Crear", modelo);
            }

            string rutaImagen = null;
            if (!string.IsNullOrEmpty(extensionReal))
            {
                rutaImagen = ImagenArchivoValidador.GuardarImagen(modelo.ImagenArchivo, extensionReal, Server);
            }

            var nuevoItem = new Item
            {
                Nombre = modelo.Nombre.Trim(),
                IdJuego = modelo.IdJuego.Value,
                Rareza = modelo.Rareza.Value,
                Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim(),
                ImagenRuta = rutaImagen,
                IdPropietario = idUsuario,
                Estado = EstadoItem.EnInventario,
                FechaCreacionUtc = DateTime.UtcNow
            };

            foreach (var atributo in atributosValidos)
            {
                nuevoItem.Atributos.Add(new AtributoItem
                {
                    Clave = atributo.Clave,
                    Valor = atributo.Valor
                });
            }

            _context.Items.Add(nuevoItem);
            _context.SaveChanges();

            TempData["Exito"] = "Ítem registrado correctamente.";
            return RedirectToAction("Index");
        }

        // GET: Vendedor/MisItems/Editar/5
        public ActionResult Editar(int? id)
        {
            if (!id.HasValue)
            {
                TempData["Error"] = "Debe especificar un ítem válido para editar.";
                return RedirectToAction("Index");
            }

            var idUsuario = ObtenerIdUsuarioActual();
            if (string.IsNullOrEmpty(idUsuario))
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account");
                }

                TempData["Error"] = "No se encontró el usuario '" + User.Identity.Name + "' en la base de datos. Ejecuta Update-Database en el proyecto AuctionHub.Infrastructure para cargar los datos iniciales.";
                return RedirectToAction("Index");
            }

            var item = _context.Items
                .AsNoTracking()
                .Include(i => i.Atributos)
                .FirstOrDefault(i => i.Id == id.Value);

            if (item == null)
            {
                TempData["Error"] = "El ítem solicitado no existe.";
                return RedirectToAction("Index");
            }

            if (!string.Equals(item.IdPropietario, idUsuario, StringComparison.Ordinal))
            {
                TempData["Error"] = "No tienes permisos para editar este ítem.";
                return RedirectToAction("Index");
            }

            if (item.Estado != EstadoItem.EnInventario)
            {
                TempData["Error"] = "Solo se pueden editar ítems que estén en inventario.";
                return RedirectToAction("Index");
            }

            var atributos = item.Atributos
                .OrderBy(a => a.Id)
                .Select(a => new AtributoItemFormViewModel
                {
                    Clave = a.Clave,
                    Valor = a.Valor
                })
                .ToList();

            if (!atributos.Any())
            {
                atributos.Add(new AtributoItemFormViewModel());
            }

            var modelo = new ItemFormViewModel
            {
                IdItem = item.Id,
                Nombre = item.Nombre,
                IdJuego = item.IdJuego,
                Rareza = item.Rareza,
                Descripcion = item.Descripcion,
                ImagenRutaActual = item.ImagenRuta,
                Atributos = atributos,
                JuegosDisponibles = ObtenerJuegosActivos(item.IdJuego),
                RarezasDisponibles = ObtenerRarezas(item.Rareza)
            };

            return View("Editar", modelo);
        }

        // POST: Vendedor/MisItems/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ItemFormViewModel modelo)
        {
            var idUsuario = ObtenerIdUsuarioActual();
            if (string.IsNullOrEmpty(idUsuario))
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account");
                }

                TempData["Error"] = "No se encontró el usuario '" + User.Identity.Name + "' en la base de datos. Ejecuta Update-Database en el proyecto AuctionHub.Infrastructure para cargar los datos iniciales.";
                return RedirectToAction("Index");
            }

            var item = _context.Items
                .Include(i => i.Atributos)
                .FirstOrDefault(i => i.Id == modelo.IdItem);

            if (item == null)
            {
                TempData["Error"] = "El ítem solicitado no existe.";
                return RedirectToAction("Index");
            }

            if (!string.Equals(item.IdPropietario, idUsuario, StringComparison.Ordinal))
            {
                TempData["Error"] = "No tienes permisos para editar este ítem.";
                return RedirectToAction("Index");
            }

            if (item.Estado != EstadoItem.EnInventario)
            {
                TempData["Error"] = "Solo se pueden editar ítems que estén en inventario.";
                return RedirectToAction("Index");
            }

            ValidarJuegoActivo(modelo.IdJuego);
            ValidarRareza(modelo.Rareza);
            var atributosValidos = ValidarYExtraerAtributos(modelo.Atributos);

            string extensionReal;
            string mensajeErrorImagen;
            if (!ImagenArchivoValidador.EsImagenValida(modelo.ImagenArchivo, false, out extensionReal, out mensajeErrorImagen))
            {
                ModelState.AddModelError("ImagenArchivo", mensajeErrorImagen);
            }

            if (!ModelState.IsValid)
            {
                modelo.ImagenRutaActual = item.ImagenRuta;
                RecargarListasFormulario(modelo);
                return View("Editar", modelo);
            }

            string rutaImagenAnterior = item.ImagenRuta;
            string nuevaRutaImagen = null;
            if (!string.IsNullOrEmpty(extensionReal))
            {
                nuevaRutaImagen = ImagenArchivoValidador.GuardarImagen(modelo.ImagenArchivo, extensionReal, Server);
                item.ImagenRuta = nuevaRutaImagen;
            }

            item.Nombre = modelo.Nombre.Trim();
            item.IdJuego = modelo.IdJuego.Value;
            item.Rareza = modelo.Rareza.Value;
            item.Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim();

            // Reemplazar atributos existentes (sin eliminación en cascada configurada en el contexto)
            if (item.Atributos.Any())
            {
                _context.AtributosItem.RemoveRange(item.Atributos.ToList());
            }

            foreach (var atributo in atributosValidos)
            {
                item.Atributos.Add(new AtributoItem
                {
                    IdItem = item.Id,
                    Clave = atributo.Clave,
                    Valor = atributo.Valor
                });
            }

            _context.SaveChanges();

            if (!string.IsNullOrEmpty(nuevaRutaImagen) && !string.IsNullOrEmpty(rutaImagenAnterior))
            {
                ImagenArchivoValidador.EliminarImagenSiExiste(rutaImagenAnterior, Server);
            }

            TempData["Exito"] = "Ítem actualizado correctamente.";
            return RedirectToAction("Index");
        }

        // POST: Vendedor/MisItems/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int? id)
        {
            if (!id.HasValue)
            {
                TempData["Error"] = "Debe especificar un ítem válido para eliminar.";
                return RedirectToAction("Index");
            }

            var idUsuario = ObtenerIdUsuarioActual();
            if (string.IsNullOrEmpty(idUsuario))
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account");
                }

                TempData["Error"] = "No se encontró el usuario '" + User.Identity.Name + "' en la base de datos. Ejecuta Update-Database en el proyecto AuctionHub.Infrastructure para cargar los datos iniciales.";
                return RedirectToAction("Index");
            }

            var item = _context.Items
                .Include(i => i.Atributos)
                .Include(i => i.Subastas)
                .FirstOrDefault(i => i.Id == id.Value);

            if (item == null)
            {
                TempData["Error"] = "El ítem solicitado no existe.";
                return RedirectToAction("Index");
            }

            if (!string.Equals(item.IdPropietario, idUsuario, StringComparison.Ordinal))
            {
                TempData["Error"] = "No tienes permisos para eliminar este ítem.";
                return RedirectToAction("Index");
            }

            if (item.Estado != EstadoItem.EnInventario)
            {
                TempData["Error"] = "Solo se pueden eliminar ítems que estén en inventario.";
                return RedirectToAction("Index");
            }

            if (item.Subastas.Any())
            {
                TempData["Error"] = "No se puede eliminar un ítem que ya tiene subastas asociadas.";
                return RedirectToAction("Index");
            }

            string rutaImagen = item.ImagenRuta;

            if (item.Atributos.Any())
            {
                _context.AtributosItem.RemoveRange(item.Atributos.ToList());
            }

            _context.Items.Remove(item);
            _context.SaveChanges();

            if (!string.IsNullOrEmpty(rutaImagen))
            {
                ImagenArchivoValidador.EliminarImagenSiExiste(rutaImagen, Server);
            }

            TempData["Exito"] = "Ítem eliminado correctamente.";
            return RedirectToAction("Index");
        }

        private string ObtenerIdUsuarioActual()
        {
            var idUsuario = User.Identity.GetUserId();
            if (!string.IsNullOrEmpty(idUsuario))
            {
                return idUsuario;
            }

            var nombre = User.Identity.Name;
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var usuario = _context.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.UserName == nombre || u.Alias == nombre);

                if (usuario != null)
                {
                    return usuario.Id;
                }
            }

            return null;
        }

        private List<SelectListItem> ObtenerJuegosActivos(int? juegoSeleccionadoId = null)
        {
            var juegos = _context.Juegos
                .AsNoTracking()
                .Where(j => j.Activo)
                .OrderBy(j => j.Nombre)
                .Select(j => new { j.Id, j.Nombre })
                .ToList();

            return juegos.Select(j => new SelectListItem
            {
                Value = j.Id.ToString(),
                Text = j.Nombre,
                Selected = juegoSeleccionadoId.HasValue && j.Id == juegoSeleccionadoId.Value
            }).ToList();
        }

        private static List<SelectListItem> ObtenerRarezas(Rareza? rarezaSeleccionada = null)
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = Rareza.Comun.ToString(), Text = "Común", Selected = rarezaSeleccionada == Rareza.Comun },
                new SelectListItem { Value = Rareza.Rara.ToString(), Text = "Rara", Selected = rarezaSeleccionada == Rareza.Rara },
                new SelectListItem { Value = Rareza.Epica.ToString(), Text = "Épica", Selected = rarezaSeleccionada == Rareza.Epica },
                new SelectListItem { Value = Rareza.Legendaria.ToString(), Text = "Legendaria", Selected = rarezaSeleccionada == Rareza.Legendaria }
            };
        }

        private void RecargarListasFormulario(ItemFormViewModel modelo)
        {
            modelo.JuegosDisponibles = ObtenerJuegosActivos(modelo.IdJuego);
            modelo.RarezasDisponibles = ObtenerRarezas(modelo.Rareza);

            if (modelo.Atributos == null || !modelo.Atributos.Any())
            {
                modelo.Atributos = new List<AtributoItemFormViewModel>
                {
                    new AtributoItemFormViewModel()
                };
            }
        }

        private void ValidarJuegoActivo(int? idJuego)
        {
            if (!idJuego.HasValue)
            {
                return;
            }

            bool existeActivo = _context.Juegos.Any(j => j.Id == idJuego.Value && j.Activo);
            if (!existeActivo)
            {
                ModelState.AddModelError("IdJuego", "El juego seleccionado no existe o no está activo.");
            }
        }

        private void ValidarRareza(Rareza? rareza)
        {
            if (!rareza.HasValue)
            {
                return;
            }

            if (!Enum.IsDefined(typeof(Rareza), rareza.Value))
            {
                ModelState.AddModelError("Rareza", "La rareza seleccionada no es válida.");
            }
        }

        private List<AtributoItemFormViewModel> ValidarYExtraerAtributos(List<AtributoItemFormViewModel> atributos)
        {
            var resultado = new List<AtributoItemFormViewModel>();
            if (atributos == null)
            {
                return resultado;
            }

            for (int i = 0; i < atributos.Count; i++)
            {
                var attr = atributos[i];
                if (attr == null)
                {
                    continue;
                }

                string clave = string.IsNullOrWhiteSpace(attr.Clave) ? null : attr.Clave.Trim();
                string valor = string.IsNullOrWhiteSpace(attr.Valor) ? null : attr.Valor.Trim();

                // Fila completamente vacía: se ignora
                if (clave == null && valor == null)
                {
                    continue;
                }

                if (clave == null || valor == null)
                {
                    ModelState.AddModelError("Atributos", "Cada atributo debe incluir tanto el nombre como el valor.");
                    continue;
                }

                if (clave.Length > 50)
                {
                    ModelState.AddModelError("Atributos", "El nombre de cada atributo no puede superar los 50 caracteres.");
                    continue;
                }

                if (valor.Length > 200)
                {
                    ModelState.AddModelError("Atributos", "El valor de cada atributo no puede superar los 200 caracteres.");
                    continue;
                }

                resultado.Add(new AtributoItemFormViewModel
                {
                    Clave = clave,
                    Valor = valor
                });
            }

            return resultado;
        }

        private static string ObtenerTextoRareza(Rareza rareza)
        {
            switch (rareza)
            {
                case Rareza.Comun:
                    return "Común";
                case Rareza.Rara:
                    return "Rara";
                case Rareza.Epica:
                    return "Épica";
                case Rareza.Legendaria:
                    return "Legendaria";
                default:
                    return "Común";
            }
        }

        private static string ObtenerTextoEstado(EstadoItem estado)
        {
            switch (estado)
            {
                case EstadoItem.EnInventario:
                    return "En inventario";
                case EstadoItem.EnSubasta:
                    return "En subasta";
                case EstadoItem.Vendido:
                    return "Vendido";
                default:
                    return "En inventario";
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}