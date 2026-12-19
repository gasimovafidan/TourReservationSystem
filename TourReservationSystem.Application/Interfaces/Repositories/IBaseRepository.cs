using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Interfaces.Repositories
{
    public interface IBaseRepository<T> where T:BaseEntity
    {
        void Add(T entity);
        void Delete(T entity);
        void Update(T entity);
        List<T> GetAll();
        T? GetById(int id);
    }
}
