namespace AuctionHub.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AtributosItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdItem = c.Int(nullable: false),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Valor = c.String(nullable: false, maxLength: 200),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Items", t => t.IdItem)
                .Index(t => t.IdItem);
            
            CreateTable(
                "dbo.Items",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        IdJuego = c.Int(nullable: false),
                        Rareza = c.Int(nullable: false),
                        Descripcion = c.String(maxLength: 500),
                        ImagenRuta = c.String(maxLength: 260),
                        IdPropietario = c.String(nullable: false, maxLength: 128),
                        Estado = c.Int(nullable: false),
                        FechaCreacionUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Juegos", t => t.IdJuego)
                .Index(t => t.IdJuego);
            
            CreateTable(
                "dbo.Juegos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Activo = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Subastas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdItem = c.Int(nullable: false),
                        IdVendedor = c.String(nullable: false, maxLength: 128),
                        PrecioBase = c.Int(nullable: false),
                        PrecioReserva = c.Int(),
                        IncrementoMinimo = c.Int(nullable: false),
                        PrecioActual = c.Int(),
                        IdGanadorActual = c.String(maxLength: 128),
                        FechaInicioUtc = c.DateTime(precision: 7, storeType: "datetime2"),
                        FechaCierreUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Estado = c.Int(nullable: false),
                        MotivoBloqueo = c.String(maxLength: 200),
                        IdAdminBloqueo = c.String(maxLength: 128),
                        FechaBloqueoUtc = c.DateTime(precision: 7, storeType: "datetime2"),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Items", t => t.IdItem)
                .Index(t => t.IdItem);
            
            CreateTable(
                "dbo.Pujas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdSubasta = c.Int(nullable: false),
                        IdPostor = c.String(nullable: false, maxLength: 128),
                        Monto = c.Int(nullable: false),
                        FechaUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        EsGanadora = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Subastas", t => t.IdSubasta)
                .Index(t => t.IdSubasta);
            
            CreateTable(
                "dbo.Billeteras",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdUsuario = c.String(nullable: false, maxLength: 128),
                        SaldoDisponible = c.Int(nullable: false),
                        SaldoRetenido = c.Int(nullable: false),
                        UltimaRecompensaUtc = c.DateTime(precision: 7, storeType: "datetime2"),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MovimientosBilletera",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdBilletera = c.Int(nullable: false),
                        Tipo = c.Int(nullable: false),
                        Monto = c.Int(nullable: false),
                        SaldoDisponibleResultante = c.Int(nullable: false),
                        SaldoRetenidoResultante = c.Int(nullable: false),
                        IdSubasta = c.Int(),
                        Descripcion = c.String(maxLength: 200),
                        FechaUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Billeteras", t => t.IdBilletera)
                .Index(t => t.IdBilletera);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.UsuariosRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.Roles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.Usuarios", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.SolicitudesVendedor",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdUsuario = c.String(nullable: false, maxLength: 128),
                        Estado = c.Int(nullable: false),
                        MotivoSolicitud = c.String(nullable: false, maxLength: 500),
                        MotivoRechazo = c.String(maxLength: 200),
                        FechaSolicitudUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        IdRevisor = c.String(maxLength: 128),
                        FechaRevisionUtc = c.DateTime(precision: 7, storeType: "datetime2"),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Alias = c.String(nullable: false, maxLength: 30),
                        NombreCompleto = c.String(maxLength: 100),
                        Documento = c.String(maxLength: 20),
                        FechaRegistroUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Estado = c.Int(nullable: false),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(precision: 7, storeType: "datetime2"),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Alias, unique: true, name: "IX_Usuarios_Alias")
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.UsuariosClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Usuarios", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.UsuariosLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.Usuarios", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Ventas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdSubasta = c.Int(nullable: false),
                        IdComprador = c.String(nullable: false, maxLength: 128),
                        IdVendedor = c.String(nullable: false, maxLength: 128),
                        PrecioFinal = c.Int(nullable: false),
                        Comision = c.Int(nullable: false),
                        MontoNeto = c.Int(nullable: false),
                        FechaUtc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Subastas", t => t.IdSubasta)
                .Index(t => t.IdSubasta);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ventas", "IdSubasta", "dbo.Subastas");
            DropForeignKey("dbo.UsuariosRoles", "UserId", "dbo.Usuarios");
            DropForeignKey("dbo.UsuariosLogins", "UserId", "dbo.Usuarios");
            DropForeignKey("dbo.UsuariosClaims", "UserId", "dbo.Usuarios");
            DropForeignKey("dbo.UsuariosRoles", "RoleId", "dbo.Roles");
            DropForeignKey("dbo.MovimientosBilletera", "IdBilletera", "dbo.Billeteras");
            DropForeignKey("dbo.AtributosItem", "IdItem", "dbo.Items");
            DropForeignKey("dbo.Pujas", "IdSubasta", "dbo.Subastas");
            DropForeignKey("dbo.Subastas", "IdItem", "dbo.Items");
            DropForeignKey("dbo.Items", "IdJuego", "dbo.Juegos");
            DropIndex("dbo.Ventas", new[] { "IdSubasta" });
            DropIndex("dbo.UsuariosLogins", new[] { "UserId" });
            DropIndex("dbo.UsuariosClaims", new[] { "UserId" });
            DropIndex("dbo.Usuarios", "UserNameIndex");
            DropIndex("dbo.Usuarios", "IX_Usuarios_Alias");
            DropIndex("dbo.UsuariosRoles", new[] { "RoleId" });
            DropIndex("dbo.UsuariosRoles", new[] { "UserId" });
            DropIndex("dbo.Roles", "RoleNameIndex");
            DropIndex("dbo.MovimientosBilletera", new[] { "IdBilletera" });
            DropIndex("dbo.Pujas", new[] { "IdSubasta" });
            DropIndex("dbo.Subastas", new[] { "IdItem" });
            DropIndex("dbo.Items", new[] { "IdJuego" });
            DropIndex("dbo.AtributosItem", new[] { "IdItem" });
            DropTable("dbo.Ventas");
            DropTable("dbo.UsuariosLogins");
            DropTable("dbo.UsuariosClaims");
            DropTable("dbo.Usuarios");
            DropTable("dbo.SolicitudesVendedor");
            DropTable("dbo.UsuariosRoles");
            DropTable("dbo.Roles");
            DropTable("dbo.MovimientosBilletera");
            DropTable("dbo.Billeteras");
            DropTable("dbo.Pujas");
            DropTable("dbo.Subastas");
            DropTable("dbo.Juegos");
            DropTable("dbo.Items");
            DropTable("dbo.AtributosItem");
        }
    }
}
