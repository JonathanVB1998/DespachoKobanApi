using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class PaymentMethodDto
    {
        public int PaymentMethodId { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreateDate { get; set; }
    }
}