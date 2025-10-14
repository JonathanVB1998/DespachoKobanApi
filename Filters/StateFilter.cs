using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class StateFilter : BaseFilter
    {
        public StateFilters EntityFilter { get; set; }
    }

    public class StateFilters : IFilter
    {
        public string Name { get; set; }
        public byte IsActive { get; set; }
    }
}