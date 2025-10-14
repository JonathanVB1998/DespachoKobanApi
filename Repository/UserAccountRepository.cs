using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class UserAccountRepository : BaseRepository<UserAccount>, IUserAccountRepository
    {
        protected readonly ReservationDbContext context;

        public UserAccountRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override UserAccount GetById(int id)
        {
            return _context.Set<UserAccount>().Where(u => u.UserId == id).FirstOrDefault();
        }

        public List<UserAccount> GetUserAccount(string email, string password)
        {
            return _context.Set<UserAccount>().Where(u => u.Email == email && u.Paswoord == password).ToList();

        }
    }
}