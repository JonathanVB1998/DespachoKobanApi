using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class RoomCatalogFilter : BaseFilter
    {
        public RoomCatalogFilters EntityFilter { get; set; }
    }

    public class RoomCatalogFilters : IFilter
    {
        public int? RoomCatalogId { get; set; }
        public int? TypeRoomId { get; set; }
        public bool? IsActive { get; set; }
    }
}