using System;
using AuctionHub.Infrastructure.Data;
using AuctionHub.Infrastructure.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;

[assembly: OwinStartup(typeof(AuctionHub.Web.Startup))]

namespace AuctionHub.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.CreatePerOwinContext<AuctionHubContext>(AuctionHubContext.Create);
            app.CreatePerOwinContext<ApplicationUserManager>(ApplicationUserManager.Create);
            app.CreatePerOwinContext<ApplicationSignInManager>(ApplicationSignInManager.Create);

            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login"),
                Provider = new CookieAuthenticationProvider
                {
                    OnValidateIdentity = SecurityStampValidator.OnValidateIdentity
                        <ApplicationUserManager, ApplicationUser>(
                            TimeSpan.FromMinutes(5),
                            (manager, user) => manager.CreateIdentityAsync(
                                user,
                                DefaultAuthenticationTypes.ApplicationCookie
                            )
                        )
                },
                SlidingExpiration = true
            });
        }
    }
}
