using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using Reservacion.Models;
using Reservacion.Repository.IRepository;
using Reservacion.Utils;

namespace Reservacion.Repository
{
    public class BaseRepository<E> : IBaseRepository<E> where E : class
    {
        public ReservationDbContext _context;

        public BaseRepository(ReservationDbContext context)
        {
            _context = context;
        }

        public E Add(E entity)
        {
           _context.Set<E>().Add(entity);
           _context.SaveChanges();
           
            return entity;
        }

        public List<E> AddRange(List<E> entity)
        {
            _context.Set<E>().AddRange(entity);
            _context.SaveChanges();

            return entity;
        }

        public void Delete(int id)
        {
            var entity = this.GetById(id);

            GenericObject.TrySetProperty(entity, "IsActive", false);

            _context.SaveChanges();
        }

        public IQueryable<E> GetAll()
        {
            return _context.Set<E>().AsQueryable();
        }

        public virtual E GetById(int id)
        {
            return _context.Set<E>().Find(id);
        }

        public void Update(E entity)
        {
            _context.Set<E>().AddOrUpdate(entity);
            _context.SaveChanges();
        }

        public void UpdateRamge(List<E> entities)
        {
            throw new NotImplementedException();
        }
    }
}