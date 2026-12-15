using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Interfaces.Repositories
{
    public interface IUserRepository:IBaseRepository<User>
    {
        User? GetUserByEmail(string email);
        bool EmailExists(string email);
    }
}
