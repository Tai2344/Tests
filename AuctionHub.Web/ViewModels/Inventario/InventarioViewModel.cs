using System.Collections.Generic;
using AuctionHub.Web.ViewModels.Items;

namespace AuctionHub.Web.ViewModels.Inventario
{
    public class InventarioViewModel
    {
        public bool EsVendedor { get; set; }

        public List<ItemCardViewModel> Items { get; set; }
            = new List<ItemCardViewModel>();
    }
}