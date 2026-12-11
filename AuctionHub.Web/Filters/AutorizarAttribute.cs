using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AuctionHub.Web.Filters
{
    public class AutorizarAttribute : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(
            AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result =
                    new RedirectResult("~/Error/NoAutorizado");
            }
            else
            {
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }
}