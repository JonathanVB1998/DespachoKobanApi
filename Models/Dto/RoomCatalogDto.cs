using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class RoomCatalogDto
    {
        public int RoomCatalogId { get; set; }

        public string Number { get; set; }

        public int TypeRoomId { get; set; }

        public int NumberPeople { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public string Description { get; set; }
    }
}