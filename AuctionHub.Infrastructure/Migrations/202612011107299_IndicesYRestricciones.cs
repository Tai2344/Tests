namespace AuctionHub.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class IndicesYRestricciones : DbMigration
    {
        public override void Up()
        {
            // Índices de consulta
            CreateIndex("dbo.Subastas", new[] { "Estado", "FechaCierreUtc" },
                name: "IX_Subastas_Estado_FechaCierreUtc");
            CreateIndex("dbo.Pujas", new[] { "IdSubasta", "Monto" },
                name: "IX_Pujas_IdSubasta_Monto");

            // Una venta por subasta
            CreateIndex("dbo.Ventas", "IdSubasta", unique: true,
                name: "UX_Ventas_IdSubasta");

            // Una sola subasta vigente por ítem (Borrador=0, Activa=1, EnCierre=2)
            Sql(@"CREATE UNIQUE NONCLUSTERED INDEX UX_Subastas_ItemVigente
                  ON dbo.Subastas (IdItem) WHERE Estado IN (0, 1, 2)");

            // Restricciones CHECK
            Sql("ALTER TABLE dbo.Billeteras ADD CONSTRAINT CK_Billeteras_Saldos CHECK (SaldoDisponible >= 0 AND SaldoRetenido >= 0)");
            Sql("ALTER TABLE dbo.MovimientosBilletera ADD CONSTRAINT CK_Movimientos_Monto CHECK (Monto > 0)");
            Sql("ALTER TABLE dbo.Pujas ADD CONSTRAINT CK_Pujas_Monto CHECK (Monto > 0)");
            Sql("ALTER TABLE dbo.Subastas ADD CONSTRAINT CK_Subastas_Precios CHECK (PrecioBase > 0 AND IncrementoMinimo > 0 AND (PrecioReserva IS NULL OR PrecioReserva >= PrecioBase) AND (PrecioActual IS NULL OR PrecioActual > 0))");
        }

        public override void Down()
        {
            Sql("ALTER TABLE dbo.Subastas DROP CONSTRAINT CK_Subastas_Precios");
            Sql("ALTER TABLE dbo.Pujas DROP CONSTRAINT CK_Pujas_Monto");
            Sql("ALTER TABLE dbo.MovimientosBilletera DROP CONSTRAINT CK_Movimientos_Monto");
            Sql("ALTER TABLE dbo.Billeteras DROP CONSTRAINT CK_Billeteras_Saldos");

            Sql("DROP INDEX UX_Subastas_ItemVigente ON dbo.Subastas");
            DropIndex("dbo.Ventas", "UX_Ventas_IdSubasta");
            DropIndex("dbo.Pujas", "IX_Pujas_IdSubasta_Monto");
            DropIndex("dbo.Subastas", "IX_Subastas_Estado_FechaCierreUtc");
        }
    }
}