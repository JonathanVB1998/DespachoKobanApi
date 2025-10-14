using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class CityFilter : BaseFilter
    {
        public CityFilters EntityFilter { get; set; }
    }

    public class CityFilters : IFilter
    {
        public string Name { get; set; }
        public byte IsActive { get; set; }
    }
}