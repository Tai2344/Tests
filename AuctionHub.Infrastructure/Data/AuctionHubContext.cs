using System;
using System.Data.Entity;
using AuctionHub.Domain.Entities;
using AuctionHub.Infrastructure.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace AuctionHub.Infrastructure.Data
{
    public class AuctionHubContext : IdentityDbContext<ApplicationUser>
    {
        public AuctionHubContext()
            : base("name=AuctionHubConnection", throwIfV1Schema: false)
        {
        }

        public static AuctionHubContext Create()
        {
            return new AuctionHubContext();
        }

        public DbSet<Juego> Juegos { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<AtributoItem> AtributosItem { get; set; }
        public DbSet<Billetera> Billeteras { get; set; }
        public DbSet<MovimientoBilletera> MovimientosBilletera { get; set; }
        public DbSet<Subasta> Subastas { get; set; }
        public DbSet<Puja> Pujas { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<SolicitudVendedor> SolicitudesVendedor { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Obligatorio primero: configura las tablas de Identity
            base.OnModelCreating(modelBuilder);

            // Tablas de Identity
            modelBuilder.Entity<ApplicationUser>().ToTable("Usuarios");
            modelBuilder.Entity<IdentityRole>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole>().ToTable("UsuariosRoles");
            modelBuilder.Entity<IdentityUserClaim>().ToTable("UsuariosClaims");
            modelBuilder.Entity<IdentityUserLogin>().ToTable("UsuariosLogins");

            // Mapeo explícito de tablas del dominio
            modelBuilder.Entity<Juego>().ToTable("Juegos");
            modelBuilder.Entity<Item>().ToTable("Items");
            modelBuilder.Entity<AtributoItem>().ToTable("AtributosItem");
            modelBuilder.Entity<Billetera>().ToTable("Billeteras");
            modelBuilder.Entity<MovimientoBilletera>().ToTable("MovimientosBilletera");
            modelBuilder.Entity<Subasta>().ToTable("Subastas");
            modelBuilder.Entity<Puja>().ToTable("Pujas");
            modelBuilder.Entity<Venta>().ToTable("Ventas");
            modelBuilder.Entity<SolicitudVendedor>().ToTable("SolicitudesVendedor");

            // Fechas en datetime2 (con y sin null)
            modelBuilder.Properties<DateTime>().Configure(p => p.HasColumnType("datetime2"));
            modelBuilder.Properties<DateTime?>().Configure(p => p.HasColumnType("datetime2"));

            // Relaciones, sin eliminación en cascada
            modelBuilder.Entity<Item>()
                .HasRequired(i => i.Juego).WithMany(j => j.Items)
                .HasForeignKey(i => i.IdJuego).WillCascadeOnDelete(false);

            modelBuilder.Entity<AtributoItem>()
                .HasRequired(a => a.Item).WithMany(i => i.Atributos)
                .HasForeignKey(a => a.IdItem).WillCascadeOnDelete(false);

            modelBuilder.Entity<Subasta>()
                .HasRequired(s => s.Item).WithMany(i => i.Subastas)
                .HasForeignKey(s => s.IdItem).WillCascadeOnDelete(false);

            modelBuilder.Entity<Puja>()
                .HasRequired(p => p.Subasta).WithMany(s => s.Pujas)
                .HasForeignKey(p => p.IdSubasta).WillCascadeOnDelete(false);

            modelBuilder.Entity<MovimientoBilletera>()
                .HasRequired(m => m.Billetera).WithMany(b => b.Movimientos)
                .HasForeignKey(m => m.IdBilletera).WillCascadeOnDelete(false);

            modelBuilder.Entity<Venta>()
                .HasRequired(v => v.Subasta).WithMany()
                .HasForeignKey(v => v.IdSubasta).WillCascadeOnDelete(false);
        }
    }
}