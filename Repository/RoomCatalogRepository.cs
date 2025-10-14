using Reservacion.Models;
using Reservacion.Models.Dto;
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
    public class RoomCatalogRepository : BaseRepository<RoomCatalog>, IRoomCatalogRepository
    {
        protected readonly ReservationDbContext context;

        public RoomCatalogRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override RoomCatalog GetById(int id)
        {
            return _context.Set<RoomCatalog>().Where(u => u.RoomCatalogId == id).FirstOrDefault();
        }

        public List<TypeRoom> getTypeRoom()
        {
            return _context.Set<TypeRoom>().Where(r => r.IsActive).ToList();
        }
        
        public List<Client> GetClient()
        {
            return _context.Set<Client>().ToList();
        }
        public int AddReservation(ReservationRequest reservation)
        {
            var addReservation = new Reservation
            {
                ClientId = reservation.clientId,
                RoomCatalogId = reservation.roomCatalogId,
                CreateDate = DateTime.Now,
                StartDate = reservation.startDate.Value,
                EndDate = reservation.endDate.Value,
                StatusReservationId = 1,
                NumberPeople = reservation.numberPeople
            };

            _context.Set<Reservation>().Add(addReservation);
            return _context.SaveChanges();
        }

        public List<RoomCatalogResponse> GetRoom(DateTime? dateEnd, DateTime? dateStart, int typeRoom, int numberOfPeople)
        {
            return _context.Set<RoomCatalog>()
    .Where(rc => rc.IsActive
        && (typeRoom == -1 || rc.TypeRoomId == typeRoom)
        && (numberOfPeople == -1 || rc.NumberPeople == numberOfPeople))
    .GroupJoin(
        _context.Set<Reservation>(),
        rc => rc.RoomCatalogId,
        r => r.RoomCatalogId,
        (rc, reservations) => new { rc, reservations }
    )
    .SelectMany(
        x => x.reservations
            .Where(r =>
                dateStart != null && dateEnd != null &&
                r.StartDate <= dateEnd && r.EndDate >= dateStart
            )
            .DefaultIfEmpty(),
        (x, res) => new { x.rc, res }
    )
    .Where(x => x.res == null) // solo deja los que NO tienen traslape
    .Join(
        _context.Set<TypeRoom>(),
        x => x.rc.TypeRoomId,
        tr => tr.TypeRoomId,
        (x, tr) => new RoomCatalogResponse
        {
            RoomCatalogId = x.rc.RoomCatalogId,
            Number = x.rc.Number,
            TypeRoomId = tr.TypeRoomId,
            TypeRoomName = tr.Name,
            NumberPeople = x.rc.NumberPeople,
            Price = x.rc.Price,
            Description = x.rc.Description
        }
    )
    .ToList();
        }
    }
}