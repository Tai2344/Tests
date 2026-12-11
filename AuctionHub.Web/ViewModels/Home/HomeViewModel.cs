using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AuctionHub.Web.ViewModels.Catalogo;
using AuctionHub.Web.ViewModels.Home;

namespace AuctionHub.Web.ViewModels.Home
{
    public class HomeViewModel
    {
        public List<SubastaCardViewModel> Destacadas { get; set; } = new List<SubastaCardViewModel>();
    }
}