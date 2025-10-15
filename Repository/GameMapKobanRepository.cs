using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class GameMapKobanRepository : BaseRepository<GameMapKoban>, IGameMapKobanRepository
    {
        protected readonly ReservationDbContext context;

        public GameMapKobanRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public string getMapLevel(int level)
        {
            return _context.Set<GameMapKoban>().Where(m => m.LevelId == level).Select(m => m.Map).FirstOrDefault();
        }

        public int getTotalMaps()
        {
            return _context.Set<GameMapKoban>().Where(m => m.IsActive).Count();
        }
        
        public string getTimeGame()
        {
            return _context.Set<ConfigKoban>().Where(c => c.ConfigId == 1).Select(c => c.ValueConfig).FirstOrDefault();
        }
    }
}