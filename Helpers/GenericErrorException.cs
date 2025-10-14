using Reservacion.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace Reservacion.Helpers
{
    public class GenericErrorException : Exception
    {
        public ErrorMessageDto GenericError { get; }

        public GenericErrorException(ErrorMessageDto genericError, HttpStatusCode statusCode)
        {
            GenericError = genericError;
            StatusCode = statusCode;
        }

        public HttpStatusCode StatusCode { get; set; }
    }
}