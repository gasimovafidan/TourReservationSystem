using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Infrastructure.Data;

namespace TourReservationSystem.Infrastructure.Repos
{
    public class UserRepository: BaseRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public bool EmailExists(string email)
        {
            return _dbSet.Any(u=> !u.IsDeleted && u.Email.ToLower() == email.ToLower());
        }

        public User? GetUserByEmail(string email)
        {
            return _dbSet.FirstOrDefault(u=> !u.IsDeleted && u.Email.ToLower() == email.ToLower());
        }
    }
}
