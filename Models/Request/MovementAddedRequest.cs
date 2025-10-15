using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Request
{
    public class MovementAddedRequest
    {
        public int LevelId { get; set; }
        public int UserId { get; set; }
        public string Minutes { get; set; }
    }
}