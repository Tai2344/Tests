using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AuctionHub.Web.Controllers
{
    public class ErrorController : Controller
    {
        [AllowAnonymous]
        public ActionResult NoAutorizado()
        {
            Response.StatusCode = 403;
            return View();
        }

        [AllowAnonymous]
        public ActionResult NoEncontrado()
        {
            Response.StatusCode = 404;
            return View();
        }

        [AllowAnonymous]
        public ActionResult ErrorServidor()
        {
            Response.StatusCode = 500;
            return View();
        }
    }
}