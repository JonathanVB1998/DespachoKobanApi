using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Response
{
    public class ReservationResponse
    {
        public int ReservationId { get; set; }
        public int ClientId { get; set; }
        public string Client { get; set; }
        public int typeRoomId { get; set; }
        public string Room { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StatusReservation { get; set; }
        public int NumberPeople { get; set; }
        
    }
}