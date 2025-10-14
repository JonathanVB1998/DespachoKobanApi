using Reservacion.Models;
using Reservacion.Models.Request;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class ReservationRepository : BaseRepository<Reservation>, IReservationRepository
    {
        protected readonly ReservationDbContext context;

        public ReservationRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }
        public override Reservation GetById(int id)
        {
            return _context.Set<Reservation>().Where(u => u.ReservationId == id).FirstOrDefault();
        }

        public List<StatusReservation> GetUserStatusReservation()
        {
            return _context.Set<StatusReservation>().ToList();
        }

        public List<PaymentMethod> GetPaymentMethod()
        {
            return _context.Set<PaymentMethod>().ToList();
        }


        public int ValidateDeleteReservation(int reservationId)
        {
            var reservation = _context.Set<Reservation>().Find(reservationId);

            if (reservation == null)
                return 0;


            TimeSpan diferencia = reservation.StartDate.Date - DateTime.Now.Date;

            if (diferencia.TotalDays >= 2)
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        public int DeleteReservation(int reservationId)
        {
            var reservation = _context.Set<Reservation>().Find(reservationId);

            if(reservation == null)
                return 0;

            reservation.StatusReservationId = 6;

            return context.SaveChanges();
        }

        public bool IsRoomAvailableForUpdate(ReservationRequest reservation)
        {
            // Obtenemos la entidad que se va a actualizar
            var updateReservation = _context.Set<Reservation>().Find(reservation.reservationId);

            if (updateReservation == null)
                return false; // No existe, no se puede actualizar

            DateTime newStart = reservation.startDate.Value;
            DateTime newEnd = reservation.endDate.Value;
            int typeRoomId = reservation.roomCatalogId;

            // Verificamos si hay otras reservaciones que se solapen
            return !_context.Set<Reservation>()
                .Any(r => r.RoomCatalogId == typeRoomId &&
                          r.ReservationId != reservation.reservationId && // ignoramos la misma reservación
                          r.StartDate <= newStart &&
                          r.EndDate >= newEnd);
        }

        public int UpdateReservation(ReservationRequest reservation)
        {
            // Obtenemos la reservación existente
            var updateReservation = _context.Set<Reservation>()
                                            .FirstOrDefault(r => r.ReservationId == reservation.reservationId);
            if (updateReservation == null)
                return 0;

            // Traemos el RoomCatalog asociado
            var roomCatalog = _context.Set<RoomCatalog>()
                                      .FirstOrDefault(rc => rc.RoomCatalogId == updateReservation.RoomCatalogId);

            if (roomCatalog != null)
            {
                // Actualizamos el TypeRoomId de esa habitación
                roomCatalog.TypeRoomId = reservation.roomCatalogId;
            }

            // Actualizamos fechas y número de personas de la reservación
            updateReservation.StartDate = reservation.startDate.Value;
            updateReservation.EndDate = reservation.endDate.Value;
            updateReservation.NumberPeople = reservation.numberPeople;

            // Guardamos cambios
            return _context.SaveChanges();
        }

        public List<ReservationResponse> GetReservation(DateTime? dateEnd, DateTime? dateStart, int cmbStatusReservation, int cmbTypeRoom, string txtClient)
        {
            if(dateStart == null)
                dateStart = new DateTime(2025, 8, 1);
            if ((dateEnd == null))
                dateEnd = new DateTime(2030, 8, 1);


            return _context.Set<Reservation>()
    .Join(
        _context.Set<Client>(),
        reservation => reservation.ClientId,
        client => client.ClientId,
        (reservation, client) => new { reservation, client }
    )
    .Join(
        _context.Set<RoomCatalog>(),
        rc => rc.reservation.RoomCatalogId,
        room => room.RoomCatalogId,
        (rc, room) => new { rc.reservation, rc.client, room }
    )
    .Join(
        _context.Set<TypeRoom>(),
        rc2 => rc2.room.TypeRoomId,
        typeroom => typeroom.TypeRoomId,
        (rc2, typeroom) => new { rc2.reservation, rc2.client, rc2.room, typeroom }
    )
    .Join(
        _context.Set<StatusReservation>(),
        rc3 => rc3.reservation.StatusReservationId,
        status => status.StatusReservationId,
        (rc3, status) => new { rc3.reservation, rc3.client, rc3.room, rc3.typeroom, status }
    )
    .Where(rc3 =>
       (string.IsNullOrEmpty(txtClient) || (rc3.client.Name + " " + rc3.client.LastName).Trim().StartsWith(txtClient.Trim())) &&
        (cmbStatusReservation == -1 || rc3.reservation.StatusReservationId == cmbStatusReservation) &&
        (cmbTypeRoom == -1 || rc3.typeroom.TypeRoomId == cmbTypeRoom) &&
        (dateStart != null && dateEnd != null && rc3.reservation.StartDate >= dateStart && rc3.reservation.EndDate <= dateEnd))
    // <-- filtras aquí
    .Select(rc3 => new ReservationResponse
    {
        ReservationId = rc3.reservation.ReservationId,
        ClientId = rc3.client.ClientId,
        Client = rc3.client.Name + " " + rc3.client.LastName,
        typeRoomId = rc3.typeroom.TypeRoomId,
        Room = rc3.room.Number + "-" + rc3.typeroom.Name,
        StartDate = rc3.reservation.StartDate,
        EndDate = rc3.reservation.EndDate,
        StatusReservation = rc3.status.Name,
        NumberPeople = rc3.reservation.NumberPeople
    })
    .ToList();
        }
    }
}