using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager.IManager
{
    public interface IUserAccountManager : IBaseManager<UserAccountDto, UserAccount>
    {
        List<UserAccountDto> GetUserAccount(string email, string password);
    }
}