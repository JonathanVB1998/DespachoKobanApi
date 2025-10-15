using System.Web.Http;
using Unity;
using Unity.WebApi;
using AutoMapper;
using Reservacion.Models;
using Reservacion.Repository.IRepository;
using Reservacion.Repository;
using Reservacion.Manager.IManager;
using Reservacion.Manager;
namespace Reservacion
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());

            container.RegisterFactory<IMapper>(c => mapperConfig.CreateMapper());

            #region Repository
            container.RegisterType<IGameMapKobanRepository, GameMapKobanRepository>();


            #endregion

            #region Manager
            container.RegisterType<IGameMapKobanManager, GameMapKobanManager>();



            #endregion

            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}