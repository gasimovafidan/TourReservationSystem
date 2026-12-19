using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Application.Validators;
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

                string fullName = ReadFullName();

                string email = ReadEmail();

                Console.WriteLine("\nPassword requirements:");
                Console.WriteLine("- Between 8 and 128 characters");
                Console.WriteLine("- At least one uppercase letter");
                Console.WriteLine("- At least one lowercase letter");
                Console.WriteLine("- At least one digit");
                Console.WriteLine("- At least one special character");

                string password = ReadPassword();

                string confirmPassword = ReadConfirmPassword(password);

                _userService.Register(
                    fullName,
                    email,
                    password,
                    confirmPassword);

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

                string email = ReadLoginEmail();

                string password = InputHelper.ReadPassword(
                    "Enter password: ");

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


        private string ReadFullName()
        {
            while (true)
            {
                try
                {
                    string fullName = InputHelper.ReadString(
                        "Enter full name: ");

                    return UserValidator.ValidateFullName(fullName);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private string ReadEmail()
        {
            while (true)
            {
                try
                {
                    string email = InputHelper.ReadString(
                        "Enter email: ");

                    email = UserValidator.ValidateEmail(email);

                    if (_userService.EmailExists(email))
                    {
                        Console.WriteLine("Email already exists!");
                        continue;
                    }

                    return email;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private string ReadPassword()
        {
            while (true)
            {
                try
                {
                    string password = InputHelper.ReadPassword(
                        "Enter password: ");

                    UserValidator.ValidatePassword(password);

                    return password;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private string ReadConfirmPassword(string password)
        {
            while (true)
            {
                try
                {
                    string confirmPassword = InputHelper.ReadPassword(
                        "Confirm password: ");

                    UserValidator.ValidateConfirmPassword(
                        password, confirmPassword);

                    return confirmPassword;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private string ReadLoginEmail()
        {
            while (true)
            {
                try
                {
                    string email = InputHelper.ReadString(
                        "Enter email: ");

                    return UserValidator.ValidateEmail(email);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public void Logout()
        {
            _userService.Logout();
        }
    }
}
