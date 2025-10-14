using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace Reservacion.Repository
{
    public class ErrorMessageRepository : BaseRepository<ErrorMessage>, IErrorMessageRepository
    {
        protected readonly ReservationDbContext context;

        public ErrorMessageRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public ErrorMessage GetErrorMessageByName(string errorName)
        {
            return _context.Set<ErrorMessage>().Where(e => e.ErrorName == errorName).FirstOrDefault();
        }

    }
}