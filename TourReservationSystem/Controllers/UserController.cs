using System;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Application.Validators;
using TourReservationSystem.ConsoleApp.Helpers;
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
                ConsoleHelper.Header("REGISTER");

                string fullName = ReadFullName();

                string email = ReadEmail();

                DisplayPasswordRequirements();

                string password = ReadPassword();

                string confirmPassword = ReadConfirmPassword(password);

                _userService.Register(
                    fullName,
                    email,
                    password,
                    confirmPassword);

                ConsoleHelper.Line();
                ConsoleHelper.Success("Registration successful!");

                ConsoleHelper.Info(
                    "You can now log in to your account.");
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error("Registration failed.");
            }
        }

        public bool Login()
        {
            try
            {
                ConsoleHelper.Header("LOGIN");

                string email = ReadLoginEmail();

                string password = InputHelper.ReadPassword(
                    "Enter password: ");

                bool isSuccess = _userService.Login(email, password);

                if (!isSuccess)
                {
                    ConsoleHelper.Error(
                        "Invalid email or password!");

                    return false;
                }

                ConsoleHelper.Line();

                ConsoleHelper.Success("Login successful!");

                ConsoleHelper.Info(
                    $"Welcome, {_userService.CurrentUserFullName}!");

                return true;
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
                return false;
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
                return false;
            }
            catch (Exception)
            {
                ConsoleHelper.Error("Login failed.");
                return false;
            }
        }

        public void Logout()
        {
            _userService.Logout();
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
                    ConsoleHelper.Error(ex.Message);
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
                        ConsoleHelper.Error(
                            "Email already exists!");

                        continue;
                    }

                    return email;
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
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
                    ConsoleHelper.Error(ex.Message);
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
                    ConsoleHelper.Error(ex.Message);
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
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        private void DisplayPasswordRequirements()
        {
            Console.WriteLine();

            ConsoleHelper.Line();

            ConsoleHelper.Info("   PASSWORD REQUIREMENTS");

            ConsoleHelper.Line();

            string[] requirements =
            {
                "Between 8 and 128 characters",
                "At least one uppercase letter",
                "At least one lowercase letter",
                "At least one digit",
                "At least one special character"
            };

            foreach (string requirement in requirements)
            {
                ConsoleHelper.WriteColor(
                    "   ◆ ", ConsoleColor.Magenta);

                ConsoleHelper.WriteLineColor(
                    requirement, ConsoleColor.White);
            }

            ConsoleHelper.Line();

            Console.WriteLine();
        }
    }
}