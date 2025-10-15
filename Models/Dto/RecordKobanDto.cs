using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class RecordKobanDto
    {
        public int RecordId { get; set; }

        public int UserId { get; set; }

        public string NameGamer { get; set; }

        public int Point { get; set; }

        public DateTime time { get; set; }
    }
}