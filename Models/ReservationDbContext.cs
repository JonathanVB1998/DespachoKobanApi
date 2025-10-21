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
        public virtual DbSet<ConfigKoban> ConfigKoban { get; set; }
        public virtual DbSet<GameMapKoban> GameMapKoban { get; set; }
        public virtual DbSet<LevelKoban> LevelKoban { get; set; }
        public virtual DbSet<RecordKoban> RecordKoban { get; set; }
        public virtual DbSet<UserKoban> UserKoban { get; set; }
        public virtual DbSet<GameLevelMovement> GameLevelMovement { get; set; }
        public virtual DbSet<GameLevelComplete> GameLevelComplete { get; set; }
        public virtual DbSet<Products> Products { get; set; }
    }
}