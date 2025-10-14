using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        protected readonly ReservationDbContext context;

        public ClientRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override Client GetById(int id)
        {
            return _context.Set<Client>().Where(u => u.ClientId == id).FirstOrDefault();
        }
    }
}