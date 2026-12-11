using System;
using AuctionHub.Application.Features.Subastas;
using Xunit;

namespace AuctionHub.Tests
{
    public class ComisionTests
    {
        [Theory]
        [InlineData(100, 5)]
        [InlineData(1000, 50)]
        [InlineData(101, 6)]
        [InlineData(999, 50)]
        [InlineData(21, 2)]
        [InlineData(20, 1)]
        [InlineData(19, 1)]
        [InlineData(1, 1)]
        public void Calcular_Al5PorCiento_RedondeaHaciaArribaConMinimoUno(int precioFinal, int esperado)
        {
            Assert.Equal(esperado, CalculadoraComision.Calcular(precioFinal));
        }

        [Fact]
        public void Calcular_PorcentajeDefecto_EsCinco()
        {
            Assert.Equal(5, CalculadoraComision.PorcentajeDefecto);
        }

        [Fact]
        public void Calcular_PorcentajeConfigurable_SeRespeta()
        {
            Assert.Equal(10, CalculadoraComision.Calcular(100, 10));
            Assert.Equal(11, CalculadoraComision.Calcular(101, 10));
        }

        [Fact]
        public void Calcular_MontoMuyGrande_NoDesborda()
        {
            Assert.Equal(107374183, CalculadoraComision.Calcular(int.MaxValue));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Calcular_PrecioNoPositivo_Lanza(int precioFinal)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadoraComision.Calcular(precioFinal));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void Calcular_PorcentajeFueraDeRango_Lanza(int porcentaje)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadoraComision.Calcular(100, porcentaje));
        }

        [Theory]
        [InlineData(100, 95)]
        [InlineData(101, 95)]
        [InlineData(1, 0)]
        public void MontoNeto_EsPrecioMenosComision(int precioFinal, int esperado)
        {
            Assert.Equal(esperado, CalculadoraComision.MontoNeto(precioFinal));
        }
    }
}