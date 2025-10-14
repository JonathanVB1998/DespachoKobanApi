using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class CityRepository : BaseRepository<City>, ICityRepository
    {
        protected readonly ReservationDbContext context;

        public CityRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override City GetById(int id)
        {
            return _context.Set<City>().Where(u => u.CityId == id).FirstOrDefault();
        }
    }
}