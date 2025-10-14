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

        public virtual DbSet<UserAccount> UserAccount { get; set; }
        public virtual DbSet<Rol> Rol { get; set; }
        public virtual DbSet<UserStatus> UserStatus { get; set; }
        public virtual DbSet<Country> Country { get; set; }
        public virtual DbSet<State> State { get; set; }
        public virtual DbSet<City> City { get; set; }
        public virtual DbSet<Client> Client { get; set; }
        public virtual DbSet<Address> Address { get; set; }
        public virtual DbSet<TypeRoom> TypeRoom { get; set; }
        public virtual DbSet<RoomCatalog> RoomCatalog { get; set; }
        public virtual DbSet<PaymentMethod> PaymentMethod { get; set; }
        public virtual DbSet<StatusReservation> StatusReservation { get; set; }
        public virtual DbSet<Reservation> Reservation { get; set; }
        public virtual DbSet<ReservationPayment> ReservationPayment { get; set; }
        public virtual DbSet<ErrorMessage> ErrorMessage { get; set; }
    }
}