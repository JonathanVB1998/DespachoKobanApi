using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Reservacion.Models.Tables;
using Reservacion.Models.Dto;

namespace Reservacion.Repository.IRepository
{
    public interface IErrorMessageRepository : IBaseRepository<ErrorMessage>
    {
        ErrorMessage GetErrorMessageByName(string errorName);
    }
}