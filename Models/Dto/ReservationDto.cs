using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }

        public int ClientId { get; set; }

        public int GuestClientId { get; set; }

        public int RoomCatalogId { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int StatusReservationId { get; set; }

        public int NumberPeople { get; set; }
    }
}