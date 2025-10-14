using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class ClientFilter : BaseFilter
    {
        public ClientFilters EntityFilter { get; set; }
    }

    public class ClientFilters : IFilter
    {
        public string Name { get; set; }
        public string LastName { get; set; }
    }
}