using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AuctionHub.Web.Controllers
{
    public class InformacionController : Controller
    {
        public ActionResult ComoUsar()
        {
            return View();
        }

        public ActionResult Terminos()
        {
            return View();
        }
    }
}