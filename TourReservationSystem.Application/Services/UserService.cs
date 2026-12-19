using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Application.Validators;

namespace TourReservationSystem.Application.Services
{
    public class UserService:IUserService
    {    
        public string? CurrentUserFullName { get; private set; }
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        public void Register(
            string fullName,
            string email,
            string password,
            string confirmPassword)
        {
            fullName = UserValidator.ValidateFullName(fullName);

            email = UserValidator.ValidateEmail(email);

            UserValidator.ValidatePassword(password);

            UserValidator.ValidateConfirmPassword(
                password, confirmPassword);

            if (_userRepository.EmailExists(email))
                throw new InvalidOperationException(
                    "Email already exists!");

            User user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = HashPassword(password)
            };

            _userRepository.Add(user);
        }


        public bool Login(string email, string password)
        {
            CurrentUserFullName = null;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            email = email.Trim().ToLowerInvariant();

            if (email.Length > 254)
                return false;

            User? user = _userRepository.GetUserByEmail(email);

            if (user == null)
                return false;

            if (!VerifyPassword(password, user.PasswordHash))
                return false;

            CurrentUserFullName = user.FullName;

            return true;
        }


        public bool EmailExists(string email)
        {
            email = UserValidator.ValidateEmail(email);

            return _userRepository.EmailExists(email);
        }

        public void Logout()
        {
            CurrentUserFullName = null;
        }

        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            return Convert.ToBase64String(salt) + "." +
                   Convert.ToBase64String(hash);
        }

        private bool VerifyPassword(string password, string storedPassword)
        {
            if (string.IsNullOrWhiteSpace(storedPassword))
                return false;

            string[] parts = storedPassword.Split('.');

            if (parts.Length != 2)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] oldHash = Convert.FromBase64String(parts[1]);

                if (salt.Length != 16 || oldHash.Length != 32)
                    return false;

                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    100000,
                    HashAlgorithmName.SHA256,
                    32
                );

                return CryptographicOperations.FixedTimeEquals(
                    oldHash, newHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
