using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class CountryFilter : BaseFilter
    {
        public CountryFilters EntityFilter { get; set; }
    }

    public class CountryFilters : IFilter
    {
        public string Name { get; set; }
        public byte IsActive { get; set; }
    }
}