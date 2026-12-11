using AuctionHub.Application.Contratos;
using AuctionHub.Infrastructure.Services;
using Autofac;
using Autofac.Integration.Mvc;
using Autofac.Integration.WebApi;
using System.Reflection;
using System.Web.Http;
using System.Web.Mvc;
using AuctionHub.Infrastructure.Data;


namespace AuctionHub.Web.App_Start
{
    public class AutofacConfig
    {
        public static void Register()
        {
            var builder = new ContainerBuilder();

            builder.RegisterControllers(Assembly.GetExecutingAssembly());

            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

            builder.RegisterType<AuctionHubContext>()
                .AsSelf()
                .InstancePerRequest();

            builder.RegisterType<BilleteraService>()
                   .As<IBilleteraService>()
                   .InstancePerRequest();

            builder.RegisterType<CatalogoService>()
                   .As<ICatalogoService>()
                   .InstancePerRequest();

            builder.RegisterType<CierreService>()
                   .As<ICierreService>()
                   .InstancePerRequest();

            builder.RegisterType<ItemService>()
                   .As<IItemService>()
                   .InstancePerRequest();

            builder.RegisterType<MisPujasService>()
                   .As<IMisPujasService>()
                   .InstancePerRequest();

            builder.RegisterType<ModeracionService>()
                   .As<IModeracionService>()
                   .InstancePerRequest();

            builder.RegisterType<PujaService>()
                   .As<IPujaService>()
                   .InstancePerRequest();

            builder.RegisterType<SubastaService>()
                   .As<ISubastaService>()
                   .InstancePerRequest();

            var container = builder.Build();

            DependencyResolver.SetResolver(
                new AutofacDependencyResolver(container)
            );

            GlobalConfiguration.Configuration.DependencyResolver =
                new AutofacWebApiDependencyResolver(container);
        }
    }
}
