using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Response
{
    public class RoomCatalogResponse
    {
        public int RoomCatalogId { get; set; }

        public string Number { get; set; }

        public int TypeRoomId { get; set; }
        public string TypeRoomName { get; set; }

        public int NumberPeople { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public string Description { get; set; }
    }
}