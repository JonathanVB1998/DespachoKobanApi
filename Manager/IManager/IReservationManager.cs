using Reservacion.Models.Dto;
using Reservacion.Models.Request;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;

namespace Reservacion.Manager.IManager
{
    public interface IReservationManager : IBaseManager<ReservationDto, Reservation>
    {
        List<StatusReservation> GetUserStatusReservation();
        List<PaymentMethod> GetPaymentMethod();
        List<ReservationResponse> GetReservation(DateTime? dateEnd, DateTime? dateStart, int cmbStatusReservation, int cmbTypeRoom, string txtClient);
        int DeleteReservation(int reservationId);
        int UpdateReservation(ReservationRequest reservation);
    }
}