using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Filters
{
    public class ReservationPaymentFilter : BaseFilter
    {
        public ReservationPaymentFilters EntityFilter { get; set; }
    }
    public class ReservationPaymentFilters : IFilter
    {
        public int? ReservationId { get; set; }
        public int? PaymentMethodId { get; set; }
    }
}