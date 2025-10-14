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
            
            container.RegisterType<IUserAccountRepository, UserAccountRepository>();
            container.RegisterType<IRolRepository, RolRepository>();
            container.RegisterType<IUserStatusRepository, UserStatusRepository>();
            container.RegisterType<ICountryRepository, CountryRepository>();
            container.RegisterType<IStateRepository, StateRepository>();
            container.RegisterType<ICityRepository, CityRepository>();
            container.RegisterType<IClientRepository, ClientRepository>();
            container.RegisterType<IAddressRepository, AddressRepository>();
            container.RegisterType<ITypeRoomRepository, TypeRoomRepository>();
            container.RegisterType<IRoomCatalogRepository, RoomCatalogRepository>();
            container.RegisterType<IReservationRepository, ReservationRepository>();
            container.RegisterType<IReservationPaymentRepository, ReservationPaymentRepository>();
            container.RegisterType<IErrorMessageRepository, ErrorMessageRepository>();

            #endregion

            #region Manager

            container.RegisterType<IUserAccountManager, UserAccountManager>();
            container.RegisterType<IRolManager, RolManager>();
            container.RegisterType<IUserStatusManager, UserStatusManager>();
            container.RegisterType<ICountryManager, CountryManager>();
            container.RegisterType<IStateManager, StateManager>();
            container.RegisterType<ICityManager, CityManager>();
            container.RegisterType<IClientManager, ClientManager>();
            container.RegisterType<IAddressManager, AddressManager>();
            container.RegisterType<ITypeRoomManager, TypeRoomManager>();
            container.RegisterType<IRoomCatalogManager, RoomCatalogManager>();
            container.RegisterType<IReservationManager, ReservationManager>();
            container.RegisterType<IReservationPaymentManager, ReservationPaymentManager>();

            #endregion

            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}