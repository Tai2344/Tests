using System;
using System.Linq;
using AuctionHub.Application.Features.Subastas;
using AuctionHub.Domain.Enums;
using Xunit;

namespace AuctionHub.Tests
{
    public class TransicionesSubastaTests
    {
        [Theory]
        [InlineData(EstadoSubasta.Borrador, EstadoSubasta.Activa)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.EnCierre)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.Cancelada)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.Bloqueada)]
        [InlineData(EstadoSubasta.EnCierre, EstadoSubasta.Adjudicada)]
        [InlineData(EstadoSubasta.EnCierre, EstadoSubasta.Desierta)]
        public void PuedeTransicionar_Permitidas(EstadoSubasta desde, EstadoSubasta hacia)
        {
            Assert.True(ReglasSubasta.PuedeTransicionar(desde, hacia));
        }

        [Theory]
        [InlineData(EstadoSubasta.Borrador, EstadoSubasta.EnCierre)]
        [InlineData(EstadoSubasta.Borrador, EstadoSubasta.Cancelada)]
        [InlineData(EstadoSubasta.Borrador, EstadoSubasta.Adjudicada)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.Activa)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.Adjudicada)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.Desierta)]
        [InlineData(EstadoSubasta.Activa, EstadoSubasta.Borrador)]
        [InlineData(EstadoSubasta.EnCierre, EstadoSubasta.Cancelada)]
        [InlineData(EstadoSubasta.EnCierre, EstadoSubasta.Bloqueada)]
        [InlineData(EstadoSubasta.EnCierre, EstadoSubasta.Activa)]
        public void PuedeTransicionar_Prohibidas(EstadoSubasta desde, EstadoSubasta hacia)
        {
            Assert.False(ReglasSubasta.PuedeTransicionar(desde, hacia));
        }

        [Theory]
        [InlineData(EstadoSubasta.Adjudicada)]
        [InlineData(EstadoSubasta.Desierta)]
        [InlineData(EstadoSubasta.Cancelada)]
        [InlineData(EstadoSubasta.Bloqueada)]
        public void EstadoTerminal_NoPuedeIrANingunLado(EstadoSubasta terminal)
        {
            Assert.True(ReglasSubasta.EsTerminal(terminal));
            Assert.False(ReglasSubasta.EstaVigente(terminal));
            foreach (var destino in Enum.GetValues(typeof(EstadoSubasta)).Cast<EstadoSubasta>())
            {
                Assert.False(ReglasSubasta.PuedeTransicionar(terminal, destino));
            }
        }

        [Theory]
        [InlineData(EstadoSubasta.Borrador)]
        [InlineData(EstadoSubasta.Activa)]
        [InlineData(EstadoSubasta.EnCierre)]
        public void EstadoVigente_NoEsTerminal(EstadoSubasta estado)
        {
            Assert.True(ReglasSubasta.EstaVigente(estado));
            Assert.False(ReglasSubasta.EsTerminal(estado));
        }

        [Fact]
        public void SoloElBorrador_SeEditaYSeElimina()
        {
            foreach (var estado in Enum.GetValues(typeof(EstadoSubasta)).Cast<EstadoSubasta>())
            {
                bool esBorrador = estado == EstadoSubasta.Borrador;
                Assert.Equal(esBorrador, ReglasSubasta.PuedeEditar(estado));
                Assert.Equal(esBorrador, ReglasSubasta.PuedeEliminar(estado));
                Assert.Equal(esBorrador, ReglasSubasta.PuedePublicar(estado));
            }
        }

        [Fact]
        public void PuedeCancelar_SoloActivaSinPujasYNoVencida()
        {
            var ahora = new DateTime(2026, 12, 11, 12, 0, 0, DateTimeKind.Utc);
            var futuro = ahora.AddHours(1);
            var pasado = ahora.AddHours(-1);

            Assert.True(ReglasSubasta.PuedeCancelar(EstadoSubasta.Activa, 0, futuro, ahora));
            Assert.False(ReglasSubasta.PuedeCancelar(EstadoSubasta.Activa, 1, futuro, ahora));
            Assert.False(ReglasSubasta.PuedeCancelar(EstadoSubasta.Activa, 0, pasado, ahora));
            Assert.False(ReglasSubasta.PuedeCancelar(EstadoSubasta.Borrador, 0, futuro, ahora));
            Assert.False(ReglasSubasta.PuedeCancelar(EstadoSubasta.Bloqueada, 0, futuro, ahora));
        }

        [Fact]
        public void ValidarFechaCierre_LimitesDeCincoMinutosYSieteDias()
        {
            var ahora = new DateTime(2026, 12, 11, 12, 0, 0, DateTimeKind.Utc);

            Assert.NotNull(ReglasSubasta.ValidarFechaCierre(ahora.AddMinutes(5).AddSeconds(-1), ahora));
            Assert.Null(ReglasSubasta.ValidarFechaCierre(ahora.AddMinutes(5), ahora));
            Assert.Null(ReglasSubasta.ValidarFechaCierre(ahora.AddDays(7), ahora));
            Assert.NotNull(ReglasSubasta.ValidarFechaCierre(ahora.AddDays(7).AddSeconds(1), ahora));
            Assert.NotNull(ReglasSubasta.ValidarFechaCierre(ahora.AddHours(-1), ahora));
        }

        [Fact]
        public void ValidarPrecios_ReservaMenorQueBase_Falla()
        {
            Assert.NotNull(ReglasSubasta.ValidarPrecios(1000, 999, 50));
            Assert.Null(ReglasSubasta.ValidarPrecios(1000, 1000, 50));
            Assert.Null(ReglasSubasta.ValidarPrecios(1000, null, 50));
            Assert.NotNull(ReglasSubasta.ValidarPrecios(0, null, 50));
            Assert.NotNull(ReglasSubasta.ValidarPrecios(1000, null, 0));
        }
    }
}