using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public void Register()
        {
            try
            {
                Console.WriteLine("=== REGISTER ===");

                string fullName = InputHelper.ReadString("Enter full name: ");

                string email = InputHelper.ReadString("Enter email: ");

                Console.WriteLine("Password requirements:");
                Console.WriteLine("- At least 8 characters");
                Console.WriteLine("- At least one uppercase letter");
                Console.WriteLine("- At least one lowercase letter");
                Console.WriteLine("- At least one digit");
                Console.WriteLine("- At least one special character");

                string password = InputHelper.ReadPassword("Enter password: ");

                string confirmPassword = InputHelper.ReadPassword("Confirm password: ");

                _userService.Register(fullName, email, password, confirmPassword);

                Console.WriteLine("Registration successful!");
            }

            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("Registration failed.");
            }
        }

        public bool Login()
        {
            try
            {
                Console.WriteLine("=== LOGIN ===");

                string email = InputHelper.ReadString("Enter email: ");

                string password = InputHelper.ReadPassword("Enter password: ");

                bool isSuccess = _userService.Login(email, password);

                if (!isSuccess)
                {
                    Console.WriteLine("Invalid email or password!");
                    return false;
                }

                Console.WriteLine("Login successful!");
                return true;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
                return false;
            }
            catch (Exception)
            {
                Console.WriteLine("Login failed.");
                return false;
            }
        }
    }
}
