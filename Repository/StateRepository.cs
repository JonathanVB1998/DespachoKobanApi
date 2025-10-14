using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class StateRepository : BaseRepository<State>, IStateRepository
    {
        protected readonly ReservationDbContext context;

        public StateRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override State GetById(int id)
        {
            return _context.Set<State>().Where(u => u.StateId == id).FirstOrDefault();
        }
    }
}