using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class GameMapKobanFilter : BaseFilter
    {
        public GameMapKobanFilters EntityFilter { get; set; }
    }

    public class GameMapKobanFilters : IFilter
    {
        public int? LevelId { get; set; }
        public bool? IsActive { get; set; }
    }
}