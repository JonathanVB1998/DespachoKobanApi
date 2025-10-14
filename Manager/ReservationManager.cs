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
    public class ReservationManager : BaseManager<ReservationDto, Reservation>, IReservationManager
    {
        public readonly IReservationRepository _reservationRepository;
        private readonly ErrorGenerator _errorGenerator;

        public ReservationManager(IReservationRepository repository, ErrorGenerator errorGenerator) : base(repository)
        {
            _reservationRepository = repository;
            _errorGenerator = errorGenerator;
        }

        public override Reservation AddConvert(ReservationDto viewModel)
        {
            return new Reservation()
            {
                ClientId = viewModel.ClientId,
                GuestClientId = viewModel.GuestClientId,
                RoomCatalogId = viewModel.RoomCatalogId,
                CreateDate = viewModel.CreateDate,
                StartDate = viewModel.StartDate,
                EndDate = viewModel.EndDate,
                StatusReservationId = viewModel.StatusReservationId,
                NumberPeople = viewModel.NumberPeople
            };
        }

        public override Reservation UpdatedConverter(ReservationDto viewModel, Reservation entity)
        {
            entity.RoomCatalogId = viewModel.RoomCatalogId;
            entity.StartDate = viewModel.StartDate;
            entity.EndDate = viewModel.EndDate;
            entity.StatusReservationId = viewModel.StatusReservationId;
            entity.NumberPeople = viewModel.NumberPeople;

            return entity;
        }

        public override ReservationDto SingleConverter(Reservation entity)
        {
            return new ReservationDto()
            {
                RoomCatalogId = entity.RoomCatalogId,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                StatusReservationId = entity.StatusReservationId,
                NumberPeople = entity.NumberPeople
            };
        }

        public override List<ReservationDto> CollectionConverter(List<Reservation> entities)
        {
            return entities.Select(p => new ReservationDto()
            {
                RoomCatalogId = p.RoomCatalogId,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                StatusReservationId = p.StatusReservationId,
                NumberPeople = p.NumberPeople
            }).ToList();
        }

        public List<StatusReservation> GetUserStatusReservation()
        {
            return _reservationRepository.GetUserStatusReservation();
        }

        public List<PaymentMethod> GetPaymentMethod()
        {
            return _reservationRepository.GetPaymentMethod();
        }

        public List<ReservationResponse> GetReservation(DateTime? dateEnd, DateTime? dateStart, int cmbStatusReservation, int cmbTypeRoom, string txtClient)
        {
            return _reservationRepository.GetReservation(dateEnd, dateStart, cmbStatusReservation, cmbTypeRoom, txtClient);

        }

        public int UpdateReservation(ReservationRequest reservation)
        {
            if (reservation.clientId == -1 || reservation.clientId == null)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectClient, HttpStatusCode.NotFound);

            if (reservation.numberPeople == -1 || reservation.numberPeople == null)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectHuesped, HttpStatusCode.NotFound);

            if (reservation.startDate > reservation.endDate)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectDateTime, HttpStatusCode.NotFound);

            bool validate = _reservationRepository.IsRoomAvailableForUpdate(reservation);

            if (!validate)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.ReservationTaken, HttpStatusCode.NotFound);

            return _reservationRepository.UpdateReservation(reservation);
        }

        public int DeleteReservation(int reservationId)
        {
            int validate = _reservationRepository.ValidateDeleteReservation(reservationId);

            if (validate == -1)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.CancelReservation, HttpStatusCode.NotFound);

            return _reservationRepository.DeleteReservation(reservationId);
        }
    }
}