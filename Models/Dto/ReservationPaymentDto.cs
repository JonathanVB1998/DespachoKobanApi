using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class ReservationPaymentDto
    {
        public int ReservationPaymentId { get; set; }

        public int ReservationId { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal AmountPaid { get; set; }

        public int PaymentMethodId { get; set; }

        public DateTime PaymentDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}