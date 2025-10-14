using Reservacion.Models.Request;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;

namespace Reservacion.Repository.IRepository
{
    public interface IReservationRepository : IBaseRepository<Reservation>
    {
        List<StatusReservation> GetUserStatusReservation();
        List<PaymentMethod> GetPaymentMethod();
        List<ReservationResponse> GetReservation(DateTime? dateEnd, DateTime? dateStart, int cmbStatusReservation, int cmbTypeRoom, string txtClient);
        int DeleteReservation(int reservationId);
        int ValidateDeleteReservation(int reservationId);
        int UpdateReservation(ReservationRequest reservation);
        bool IsRoomAvailableForUpdate(ReservationRequest reservation);
    }
}