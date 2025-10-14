using Reservacion.Models.Dto;
using Reservacion.Models.Request;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager.IManager
{
    public interface IRoomCatalogManager : IBaseManager<RoomCatalogDto, RoomCatalog>
    {
        List<TypeRoom> getTypeRoom();
        List<ClientDto> GetClient();
        List<RoomCatalogResponse> GetRoom(DateTime? dateEnd, DateTime? dateStart, int typeRoom, int numberOfPeople);
        int AddReservation(ReservationRequest reservation);
    }
}