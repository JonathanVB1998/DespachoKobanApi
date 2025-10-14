using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class AddressFilter : BaseFilter
    {
        public AddressFilters EntityFilter { get; set; }
    }

    public class AddressFilters : IFilter
    {
        public int? ClientId { get; set; }
        public string Street { get; set; }
        public string ZipCode { get; set; }
    }
}