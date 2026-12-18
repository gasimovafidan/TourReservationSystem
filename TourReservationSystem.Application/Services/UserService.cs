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


        public void Register(
     string fullName,
     string email,
     string password,
     string confirmPassword)
        {
            fullName = ValidateFullName(fullName);

            email = ValidateEmail(email);

            ValidatePassword(password);

            if (string.IsNullOrWhiteSpace(confirmPassword))
                throw new ArgumentException("Confirm password cannot be empty!");

            if (password != confirmPassword)
                throw new ArgumentException("Passwords do not match!");

            if (_userRepository.EmailExists(email))
                throw new InvalidOperationException("Email already exists!");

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

            email = email.Trim().ToLowerInvariant();

            if (email.Length > 254)
                return false;

            User? user = _userRepository.GetUserByEmail(email);

            if (user == null)
                return false;

            return VerifyPassword(password, user.PasswordHash);
        }
        private string ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name cannot be empty!");

            string[] parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new ArgumentException("Enter your first and last name!");

            foreach (string part in parts)
            {
                if (!char.IsLetter(part[0]) ||
                    !char.IsLetter(part[^1]))
                    throw new ArgumentException("Name must start and end with a letter!");

                for (int i = 0; i < part.Length; i++)
                {
                    char c = part[i];

                    if (!char.IsLetter(c) && c != '-' && c != '\'')
                        throw new ArgumentException("Invalid characters in full name!");

                    if (i > 0 &&
                        !char.IsLetter(c) &&
                        !char.IsLetter(part[i - 1]))
                        throw new ArgumentException("Invalid consecutive special characters!");
                }
            }

            fullName = string.Join(" ", parts);

            if (fullName.Length > 100)
                throw new ArgumentException("Full name cannot exceed 100 characters!");

            return fullName;
        }

        private string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty!");

            email = email.Trim();

            if (email.Any(char.IsWhiteSpace))
                throw new ArgumentException("Email cannot contain spaces!");

            if (!email.Contains('@') || !email.Contains('.'))
                throw new ArgumentException("Invalid email!");

            if (email.Length > 254)
                throw new ArgumentException("Email is too long!");

            return email.ToLowerInvariant();
        }

        private void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty!");

            if (password.Length < 8)
                throw new ArgumentException("Password must contain at least 8 characters!");

            if (password.Length > 128)
                throw new ArgumentException("Password cannot exceed 128 characters!");

            if (!password.Any(char.IsUpper))
                throw new ArgumentException("Password must contain an uppercase letter!");

            if (!password.Any(char.IsLower))
                throw new ArgumentException("Password must contain a lowercase letter!");

            if (!password.Any(char.IsDigit))
                throw new ArgumentException("Password must contain a digit!");

            if (!password.Any(c =>
                char.IsPunctuation(c) || char.IsSymbol(c)))
                throw new ArgumentException("Password must contain a special character!");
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
