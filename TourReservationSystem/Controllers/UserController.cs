using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;

namespace TourReservationSystem.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public void Register(string fullName, string email, string password, string confirmPassword)
        {
            _userService.Register(fullName, email, password, confirmPassword);
        }

        public bool Login(string email, string password)
        {
            return _userService.Login(email, password);
        }
    }
}
