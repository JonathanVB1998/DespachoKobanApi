using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class ErrorMessageDto
    {
        public int ErrorMessageId { get; set; }
        public string Description { get; set; }
        public string ErrorName { get; set; }
    }
}