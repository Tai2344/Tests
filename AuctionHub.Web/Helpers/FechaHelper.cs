using System;

namespace AuctionHub.Web.Helpers
{
    public static class FechaHelper
    {
        private static readonly TimeZoneInfo Zona =
            TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");

        public static DateTime AHoraLocal(DateTime utc)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zona);
        }

        public static DateTime AUtc(DateTime local)
        {
            return TimeZoneInfo.ConvertTimeToUtc(
                DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Zona);
        }
    }
}
