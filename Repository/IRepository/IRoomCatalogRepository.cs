using Reservacion.Models.Dto;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using Reservacion.Models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository.IRepository
{
    public interface IRoomCatalogRepository : IBaseRepository<RoomCatalog>
    {
        List<TypeRoom> getTypeRoom();
        List<Client> GetClient();
        List<RoomCatalogResponse> GetRoom(DateTime? dateEnd, DateTime? dateStart, int typeRoom, int numberOfPeople);
        int AddReservation(ReservationRequest reservation);
    }
}