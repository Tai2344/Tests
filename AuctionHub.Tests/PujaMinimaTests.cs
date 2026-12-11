using AuctionHub.Application.Features.Pujas;
using Xunit;

namespace AuctionHub.Tests
{
    public class PujaMinimaTests
    {
        [Fact]
        public void PujaMinima_SinPujas_EsElPrecioBase()
        {
            Assert.Equal(1000, ReglasPuja.PujaMinima(1000, null, 50));
        }

        [Fact]
        public void PujaMinima_ConPujas_EsPrecioActualMasIncremento()
        {
            Assert.Equal(1250, ReglasPuja.PujaMinima(1000, 1200, 50));
        }

        [Fact]
        public void PujaMinima_PrimeraPuja_IgnoraElIncremento()
        {
            Assert.Equal(1000, ReglasPuja.PujaMinima(1000, null, 999));
        }

        [Theory]
        [InlineData(999, false)]
        [InlineData(1000, true)]
        [InlineData(5000, true)]
        public void EsMontoValido_PrimeraPuja(int monto, bool esperado)
        {
            Assert.Equal(esperado, ReglasPuja.EsMontoValido(monto, 1000, null, 50));
        }

        [Theory]
        [InlineData(1200, false)]
        [InlineData(1249, false)]
        [InlineData(1250, true)]
        [InlineData(1300, true)]
        public void EsMontoValido_ConPujas(int monto, bool esperado)
        {
            Assert.Equal(esperado, ReglasPuja.EsMontoValido(monto, 1000, 1200, 50));
        }
    }
}