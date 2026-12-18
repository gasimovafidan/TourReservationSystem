using Microsoft.EntityFrameworkCore;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Infrastructure.Data;

namespace TourReservationSystem.Infrastructure.Repos
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public bool EmailExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.");

            email = email.Trim();

            return _dbSet.Any(u =>
                !u.IsDeleted && u.Email == email);
        }

        public User? GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.");

            email = email.Trim();

            return _dbSet
                .AsNoTracking()
                .FirstOrDefault(u =>
                    !u.IsDeleted && u.Email == email);
        }
    }
}