using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class UserStatusFilter : BaseFilter
    {
        public UserStatusFilters EntityFilter { get; set; }
    }
    public class UserStatusFilters : IFilter
    {
        public string Name { get; set; }
        public byte IsActive { get; set; }
    }
}