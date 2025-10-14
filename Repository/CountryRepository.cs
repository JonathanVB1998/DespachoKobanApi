using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class CountryRepository : BaseRepository<Country>, ICountryRepository
    {
        protected readonly ReservationDbContext context;

        public CountryRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override Country GetById(int id)
        {
            return _context.Set<Country>().Where(u => u.CountryId == id).FirstOrDefault();
        }
    }
}