using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class TypeRoomFilter : BaseFilter
    {
        public TypeRoomFilters EntityFilter { get; set; }
    }

    public class TypeRoomFilters : IFilter
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}