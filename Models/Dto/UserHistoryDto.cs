using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class UserHistoryDto
    {
        public int UserHistoryId { get; set; }

        public int UserId { get; set; }

        public int OwnerId { get; set; }

        public string LastValue { get; set; }

        public string NewValue { get; set; }

        public DateTime CreateDate { get; set; }
    }
}