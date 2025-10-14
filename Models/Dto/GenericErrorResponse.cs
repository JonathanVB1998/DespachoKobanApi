using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class GenericErrorResponse
    {
        public int ErrorType { get; set; }
        public string ErrorName { get; set; }
        public string ErrorMessage { get; set; }
    }
}