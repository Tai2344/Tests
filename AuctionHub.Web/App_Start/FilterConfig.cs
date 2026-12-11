using System.Web;
using System.Web.Mvc;
using AuctionHub.Web.Filters;

namespace AuctionHub.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(
            GlobalFilterCollection filters)
        {
            filters.Add(new RegistroErroresFilter());
            filters.Add(new HandleErrorAttribute());
        }
    }
}
