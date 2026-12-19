using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Infrastructure.Data;

namespace TourReservationSystem.Infrastructure.Repos
{
    public class BaseRepository<T>: IBaseRepository<T> where T: BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public void Add(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            if (entity.IsDeleted)
                throw new InvalidOperationException("Entity is already deleted.");

            entity.IsDeleted = true;
            _context.SaveChanges();
        }

        public List<T> GetAll()
        {
            return _dbSet.Where(x=>!x.IsDeleted).ToList();
        }

        public virtual T? GetById(int id)
        {
            return _dbSet.FirstOrDefault(
                x => x.Id == id && !x.IsDeleted);
        }

        public void Update(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            if (entity.IsDeleted)
                throw new InvalidOperationException("Deleted entity cannot be updated.");

            _dbSet.Update(entity);
            _context.SaveChanges();
        }
    }
}
