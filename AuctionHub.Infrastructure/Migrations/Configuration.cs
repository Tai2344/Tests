using System;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using AuctionHub.Domain.Entities;
using AuctionHub.Domain.Enums;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Infrastructure.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace AuctionHub.Infrastructure.Migrations
{

    internal sealed class Configuration : DbMigrationsConfiguration<AuctionHub.Infrastructure.Data.AuctionHubContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        private const int SaldoInicial = 45000;

        protected override void Seed(AuctionHubContext context)
        {
            SembrarRoles(context);
            SembrarUsuarios(context);
            SembrarCatalogo(context);

            base.Seed(context);
        }
        private static void SembrarRoles(AuctionHubContext context)
        {
            var roles = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

            foreach (var nombre in new[] { "Comprador", "Vendedor", "Administrador" })
            {
                if (!roles.RoleExists(nombre))
                {
                    roles.Create(new IdentityRole(nombre));
                }
            }
        }

        private static void SembrarUsuarios(AuctionHubContext context)
        {
            var manager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            CrearUsuario(context, manager, "admin@auctionhub.com", "AdminDemo", "Admin123",
                new[] { "Administrador" }, false);

            CrearUsuario(context, manager, "vendedor@auctionhub.com", "VendedorDemo", "Vendedor123",
                new[] { "Comprador", "Vendedor" }, true);

            CrearUsuario(context, manager, "comprador@auctionhub.com", "CompradorDemo", "Comprador123",
                new[] { "Comprador" }, true);
        }

        private static void CrearUsuario(AuctionHubContext context, UserManager<ApplicationUser> manager,
            string correo, string alias, string clave, string[] roles, bool conBilletera)
        {
            var usuario = manager.FindByEmail(correo);

            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = alias,
                    Email = correo,
                    Alias = alias,
                    FechaRegistroUtc = DateTime.UtcNow,
                    Estado = EstadoUsuario.Activo
                };

                var resultado = manager.Create(usuario, clave);
                if (!resultado.Succeeded)
                {
                    throw new InvalidOperationException("No se pudo crear " + correo + ": " + string.Join("; ", resultado.Errors));
                }

                manager.AddToRoles(usuario.Id, roles);
            }

            if (!usuario.EmailConfirmed)
            {
                usuario.EmailConfirmed = true;
                manager.Update(usuario);
            }

            if (conBilletera && !context.Billeteras.Any(b => b.IdUsuario == usuario.Id))
            {
                var billetera = new Billetera
                {
                    IdUsuario = usuario.Id,
                    SaldoDisponible = SaldoInicial,
                    SaldoRetenido = 0
                };

                billetera.Movimientos.Add(new MovimientoBilletera
                {
                    Tipo = TipoMovimiento.SaldoInicial,
                    Monto = SaldoInicial,
                    SaldoDisponibleResultante = SaldoInicial,
                    SaldoRetenidoResultante = 0,
                    Descripcion = "Saldo inicial",
                    FechaUtc = DateTime.UtcNow
                });

                context.Billeteras.Add(billetera);
                context.SaveChanges();
            }
        }

        private static Item NuevoItem(string nombre, Juego juego, Rareza rareza, EstadoItem estado, string idPropietario)
        {
            return new Item
            {
                Nombre = nombre,
                IdJuego = juego.Id,
                Rareza = rareza,
                Estado = estado,
                Descripcion = "Ítem de demostración.",
                IdPropietario = idPropietario,
                FechaCreacionUtc = DateTime.UtcNow
            };
        }

        private static Subasta NuevaSubasta(Item item, string idVendedor, int precioBase, int incremento, int? reserva, DateTime cierreUtc)
        {
            return new Subasta
            {
                IdItem = item.Id,
                IdVendedor = idVendedor,
                PrecioBase = precioBase,
                PrecioReserva = reserva,
                IncrementoMinimo = incremento,
                FechaInicioUtc = DateTime.UtcNow,
                FechaCierreUtc = cierreUtc,
                Estado = EstadoSubasta.Activa
            };
        }

        private static void SembrarCatalogo(AuctionHubContext context)
        {
            if (context.Juegos.Any())
            {
                return;
            }

            var vendedor = context.Users.First(u => u.Alias == "VendedorDemo");
            var ahora = DateTime.UtcNow;


            var cs2 = new Juego { Nombre = "Counter-Strike 2", Activo = true };
            var dota = new Juego { Nombre = "Dota 2", Activo = true };
            var tf2 = new Juego { Nombre = "Team Fortress 2", Activo = true };
            var rust = new Juego { Nombre = "Rust", Activo = true };

            context.Juegos.AddRange(new[] { cs2, dota, tf2, rust });
            context.SaveChanges();

            var id = vendedor.Id;
            var enSub = EstadoItem.EnSubasta;
            var enInv = EstadoItem.EnInventario;

            // Ítems con subasta activa
            var captain = NuevoItem("Unusual Team Captain", tf2, Rareza.Legendaria, enSub, id);
            var tyrolean = NuevoItem("Vintage Tyrolean", tf2, Rareza.Epica, enSub, id);
            var cowBell = NuevoItem("Strange Cow Bell", tf2, Rareza.Epica, enSub, id);
            var rocket = NuevoItem("Strange Rocket Launcher", tf2, Rareza.Rara, enSub, id);
            var eagle = NuevoItem("Desert Eagle | Firebreathing (Factory New)", cs2, Rareza.Rara, enSub, id);
            var ak47 = NuevoItem("AK-47 | Crane Flight (Factory New)", cs2, Rareza.Epica, enSub, id);
            var bracers = NuevoItem("Bracers of the Crystalline Queen", dota, Rareza.Comun, enSub, id);
            var sawedOff = NuevoItem("Sawed-Off | Fusion (Factory New)", cs2, Rareza.Comun, enSub, id);
            var chestPlate = NuevoItem("Forest Raiders Metal Chest Plate", rust, Rareza.Rara, enSub, id);

            // Ítems en inventario
            var hook = NuevoItem("Dragonclaw Hook", dota, Rareza.Legendaria, enInv, id);
            var unities = NuevoItem("Unities of Discord - Weapon", dota, Rareza.Epica, enInv, id);
            var awp = NuevoItem("AWP | Queen's Gambit (Factory New)", cs2, Rareza.Legendaria, enInv, id);
            var wolfsden = NuevoItem("Wolfsden Gift", dota, Rareza.Rara, enInv, id);
            var vest = NuevoItem("Tempered Roadsign Vest", rust, Rareza.Comun, enInv, id);
            var gloves = NuevoItem("Forest Raiders Roadsign Gloves", rust, Rareza.Epica, enInv, id);
            var pants = NuevoItem("Forest Raiders Roadsign Pants", rust, Rareza.Legendaria, enInv, id);

            tyrolean.Atributos.Add(new AtributoItem { Clave = "Clase", Valor = "Medic" });
            tyrolean.Atributos.Add(new AtributoItem { Clave = "Tipo", Valor = "Sombrero" });
            tyrolean.Atributos.Add(new AtributoItem { Clave = "Calidad", Valor = "Vintage" });

            context.Items.AddRange(new[]
            {
                captain, tyrolean, cowBell, rocket, eagle, ak47, bracers, sawedOff, chestPlate,
                hook, unities, awp, wolfsden, vest, gloves, pants
            });
            context.SaveChanges();

            context.Subastas.AddRange(new[]
            {
                NuevaSubasta(captain, id, 3500, 100, null, ahora.AddDays(6).AddHours(22)),
                NuevaSubasta(tyrolean, id, 6600, 200, null, ahora.AddDays(3).AddHours(23)),
                NuevaSubasta(cowBell, id, 2900, 100, null, ahora.AddDays(4)),
                NuevaSubasta(rocket, id, 2500, 100, null, ahora.AddDays(3)),
                NuevaSubasta(eagle, id, 7250, 250, null, ahora.AddDays(5)),
                NuevaSubasta(ak47, id, 28000, 500, 35000, ahora.AddDays(2)),
                NuevaSubasta(bracers, id, 800, 50, null, ahora.AddDays(1)),
                NuevaSubasta(sawedOff, id, 1000, 50, 1500, ahora.AddDays(6)),
                NuevaSubasta(chestPlate, id, 1800, 100, null, ahora.AddHours(15))
            });
            context.SaveChanges();
        }
    
    }
}