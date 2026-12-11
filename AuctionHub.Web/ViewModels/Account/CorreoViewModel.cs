using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AuctionHub.Web.ViewModels.Account
{
    public class CorreoViewModel
    {
        [Required, EmailAddress]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; }
    }
}