using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class ReservationPaymentRepository : BaseRepository<ReservationPayment>, IReservationPaymentRepository
    {
        protected readonly ReservationDbContext context;

        public ReservationPaymentRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override ReservationPayment GetById(int id)
        {
            return _context.Set<ReservationPayment>().Where(u => u.ReservationPaymentId == id).FirstOrDefault();
        }
    }
}