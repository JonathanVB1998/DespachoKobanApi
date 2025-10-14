using System.Data.Entity;
using Reservacion.Models.Tables;
namespace Reservacion.Models
{
    public class ReservationDbContext : DbContext
    {
        public ReservationDbContext() : base("MiConexion")
        {
            Configuration.LazyLoadingEnabled = false;
        }
        public virtual DbSet<ErrorMessage> ErrorMessage { get; set; }
    }
}