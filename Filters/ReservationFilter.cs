using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class ReservationFilter : BaseFilter
    {
        public ReservationFilters EntityFilter { get; set; }
    }

    public class ReservationFilters : IFilter
    {
        public int? ClientId { get; set; }
        public int GuestClientId { get; set; }
        public int RoomCatalogId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? StatusReservationId { get; set; }
    }
}