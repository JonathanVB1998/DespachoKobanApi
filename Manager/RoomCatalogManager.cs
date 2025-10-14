using Reservacion.Helpers;
using Reservacion.Manager.IManager;
using Reservacion.Models.Dto;
using Reservacion.Models.Enums;
using Reservacion.Models.Request;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using Reservacion.Repository;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace Reservacion.Manager
{
    public class RoomCatalogManager : BaseManager<RoomCatalogDto, RoomCatalog>, IRoomCatalogManager
    {
        public readonly IRoomCatalogRepository _roomCatalogRepository;
        private readonly ErrorGenerator _errorGenerator;

        public RoomCatalogManager(IRoomCatalogRepository repository, ErrorGenerator errorGenerator) : base(repository)
        {
            _roomCatalogRepository = repository;
            _errorGenerator = errorGenerator;
        }

        public override RoomCatalog AddConvert(RoomCatalogDto viewModel)
        {
            return new RoomCatalog()
            {
                Number = viewModel.Number,
                TypeRoomId = viewModel.TypeRoomId,
                NumberPeople = viewModel.NumberPeople,
                Price = viewModel.Price,
                IsActive = viewModel.IsActive,
                Description = viewModel.Description
            };
        }

        public override RoomCatalog UpdatedConverter(RoomCatalogDto viewModel, RoomCatalog entity)
        {
            entity.Number = viewModel.Number;
            entity.TypeRoomId = viewModel.TypeRoomId;
            entity.NumberPeople = viewModel.NumberPeople;
            entity.Price = viewModel.Price;
            entity.IsActive = viewModel.IsActive;
            entity.Description = viewModel.Description;

            return entity;
        }

        public override RoomCatalogDto SingleConverter(RoomCatalog entity)
        {
            return new RoomCatalogDto()
            {
                Number = entity.Number,
                TypeRoomId = entity.TypeRoomId,
                NumberPeople = entity.NumberPeople,
                Price = entity.Price,
                IsActive = entity.IsActive,
                Description = entity.Description,
            };
        }

        public override List<RoomCatalogDto> CollectionConverter(List<RoomCatalog> entities)
        {
            return entities.Select(p => new RoomCatalogDto()
            {
                Number = p.Number,
                TypeRoomId = p.TypeRoomId,
                NumberPeople = p.NumberPeople,
                Price = p.Price,
                IsActive = p.IsActive,
                Description = p.Description
            }).ToList();
        }

        public List<TypeRoom> getTypeRoom()
        {
            return _roomCatalogRepository.getTypeRoom();
        }
        
        public List<ClientDto> GetClient()
        {
            return _roomCatalogRepository.GetClient().Select(c => new ClientDto {
                ClientId = c.ClientId,
                Name = (c.Name + " " + c.LastName)
            }).ToList();
        }
        public int AddReservation(ReservationRequest reservation)
        {
            if (reservation.clientId == -1 || reservation.clientId == null)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectClient, HttpStatusCode.NotFound);

            if (reservation.numberPeople == -1 || reservation.numberPeople == null)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectHuesped, HttpStatusCode.NotFound);

            if (reservation.startDate > reservation.endDate)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectDateTime, HttpStatusCode.NotFound);

            return _roomCatalogRepository.AddReservation(reservation);
        }

        public List<RoomCatalogResponse> GetRoom(DateTime? dateEnd, DateTime? dateStart, int typeRoom, int numberOfPeople)
        {
            return _roomCatalogRepository.GetRoom(dateEnd, dateStart, typeRoom, numberOfPeople);
        }
    }
}