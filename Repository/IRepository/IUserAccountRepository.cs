using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System.Collections.Generic;


namespace Reservacion.Repository.IRepository
{
    public interface IUserAccountRepository : IBaseRepository<UserAccount>
    {
        List<UserAccount> GetUserAccount(string email, string Password);
    }
}