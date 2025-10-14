using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("ReservationPayment")]
    public partial class ReservationPayment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReservationPaymentId { get; set; }

        [Required]
        public int ReservationId { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        public decimal AmountPaid { get; set; }

        [Required]
        public int PaymentMethodId { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public virtual Reservation Reservation { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }
    }
}