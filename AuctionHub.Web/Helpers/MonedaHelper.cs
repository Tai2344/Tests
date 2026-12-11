using System.Globalization;

namespace AuctionHub.Web.Helpers
{
    public static class MonedaHelper
    {
        public static string Formatear(int monto)
        {
            string texto = monto.ToString("N0", CultureInfo.InvariantCulture);
            return texto.Replace(",", ".");
        }
    }
}