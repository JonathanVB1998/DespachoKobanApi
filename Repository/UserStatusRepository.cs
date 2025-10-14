using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class UserStatusRepository : BaseRepository<UserStatus>, IUserStatusRepository
    {
        protected readonly ReservationDbContext context;

        public UserStatusRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override UserStatus GetById(int id)
        {
            return _context.Set<UserStatus>().Where(u => u.UserStatusId == id).FirstOrDefault();
        }
    }
}