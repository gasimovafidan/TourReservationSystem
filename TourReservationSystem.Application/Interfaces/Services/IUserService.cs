using System;
using System.Collections.Generic;
using System.Text;

namespace TourReservationSystem.Application.Interfaces.Services
{
    public interface IUserService
    {
        string? CurrentUserFullName { get; }
        void Register(string fullName, string email, string password, string confirmPassword);
        bool Login(string email, string password);
        bool EmailExists(string email);
        void Logout();
    }
}
