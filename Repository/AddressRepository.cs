using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class AddressRepository : BaseRepository<Address>, IAddressRepository
    {
        protected readonly ReservationDbContext context;

        public AddressRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override Address GetById(int id)
        {
            return _context.Set<Address>().Where(u => u.AddressId == id).FirstOrDefault();
        }
    }
}