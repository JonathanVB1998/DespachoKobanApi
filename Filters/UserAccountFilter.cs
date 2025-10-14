using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class UserAccountFilter : BaseFilter
    {
        public UserAccountFilters EntityFilter { get; set; }
    }

    public class UserAccountFilters : IFilter
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int? RolId { get; set; }
        public int? UserStatusId { get; set; }

    }
}