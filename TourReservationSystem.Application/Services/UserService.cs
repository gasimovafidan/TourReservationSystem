using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        public void Register(string fullName, string email, string password, string confirmPassword)
        {
            ValidateFullName(fullName);
            fullName = fullName.Trim();

            email = ValidateEmail(email);

            if (_userRepository.EmailExists(email))
                throw new Exception("Email already exists!");

            ValidatePassword(password);

            if (password != confirmPassword)
                throw new Exception("Passwords do not match!");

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
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            email = email.Trim().ToLower();

            User? user = _userRepository.GetUserByEmail(email);

            if (user == null)
                return false;

            return VerifyPassword(password, user.PasswordHash);
        }

        private void ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Full name cannot be empty!");

            string[] parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new Exception("Enter your first and last name!");

            foreach (char c in fullName)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                    throw new Exception("Invalid characters in full name!");
            }
        }

        private string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email cannot be empty!");

            email = email.Trim();

            if (!email.Contains('@') || !email.Contains('.'))
                throw new Exception("Invalid email!");

            return email.ToLower();
        }

        private void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password cannot be empty!");

            if (password.Length < 8)
                throw new Exception("Password must contain at least 8 characters!");

            if (!password.Any(char.IsUpper))
                throw new Exception("Password must contain uppercase letter!");

            if (!password.Any(char.IsLower))
                throw new Exception("Password must contain lowercase letter!");

            if (!password.Any(char.IsDigit))
                throw new Exception("Password must contain a digit!");

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
                throw new Exception("Password must contain special character!");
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
            string[] parts = storedPassword.Split('.');

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] oldHash = Convert.FromBase64String(parts[1]);

            byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            return CryptographicOperations.FixedTimeEquals(oldHash, newHash);
        }
    }
}
