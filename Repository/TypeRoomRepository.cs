using Reservacion.Models;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository
{
    public class TypeRoomRepository : BaseRepository<TypeRoom>, ITypeRoomRepository
    {
        protected readonly ReservationDbContext context;

        public TypeRoomRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public override TypeRoom GetById(int id)
        {
            return _context.Set<TypeRoom>().Where(u => u.TypeRoomId == id).FirstOrDefault();
        }

        public List<TypeRoom> GetTypeRoom()
        {
            return _context.Set<TypeRoom>().Where(t => t.IsActive).ToList();
        }
    }
}