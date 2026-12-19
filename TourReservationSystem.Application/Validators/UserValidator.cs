using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace TourReservationSystem.Application.Validators
{
    public static class UserValidator
    {
        public static string ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException(
                    "Full name cannot be empty!");

            string[] parts = fullName.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new ArgumentException(
                    "Enter your first and last name!");

            foreach (string part in parts)
            {
                if (part.Length < 2)
                    throw new ArgumentException(
                        "Each name must contain at least 2 characters!");

                if (!char.IsLetter(part[0]) ||
                    !char.IsLetter(part[^1]))
                {
                    throw new ArgumentException(
                        "Name must start and end with a letter!");
                }

                for (int i = 0; i < part.Length; i++)
                {
                    char c = part[i];

                    if (!char.IsLetter(c) && c != '-' && c != '\'')
                    {
                        throw new ArgumentException(
                            "Invalid characters in full name!");
                    }

                    if (i > 0 &&
                        !char.IsLetter(c) &&
                        !char.IsLetter(part[i - 1]))
                    {
                        throw new ArgumentException(
                            "Invalid consecutive special characters!");
                    }
                }
            }

            fullName = string.Join(" ", parts);

            if (fullName.Length > 100)
                throw new ArgumentException(
                    "Full name cannot exceed 100 characters!");

            return fullName;
        }

        public static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "Email cannot be empty!");

            email = email.Trim();

            if (email.Length > 254)
                throw new ArgumentException(
                    "Email is too long!");

            if (email.Any(char.IsWhiteSpace))
                throw new ArgumentException(
                    "Email cannot contain spaces!");

            if (email.Count(c => c == '@') != 1)
                throw new ArgumentException(
                    "Email must contain exactly one @ symbol!");

            string[] parts = email.Split('@');

            string username = parts[0];
            string domain = parts[1];

            if (username.Length == 0 || domain.Length == 0)
                throw new ArgumentException(
                    "Invalid email format!");

            if (username.Length > 64)
                throw new ArgumentException(
                    "Email username is too long!");

            if (username.StartsWith('.') ||
                username.EndsWith('.') ||
                username.Contains(".."))
            {
                throw new ArgumentException(
                    "Invalid email username!");
            }

            if (!username.All(c =>
                char.IsLetterOrDigit(c) ||
                c == '.' ||
                c == '_' ||
                c == '-' ||
                c == '+'))
            {
                throw new ArgumentException(
                    "Invalid characters in email!");
            }

            if (!domain.Contains('.') ||
                domain.StartsWith('.') ||
                domain.EndsWith('.') ||
                domain.Contains(".."))
            {
                throw new ArgumentException(
                    "Invalid email domain!");
            }

            string[] domainParts = domain.Split('.');

            foreach (string part in domainParts)
            {
                if (part.Length == 0 || part.Length > 63)
                    throw new ArgumentException(
                        "Invalid email domain!");

                if (part.StartsWith('-') || part.EndsWith('-'))
                    throw new ArgumentException(
                        "Invalid email domain!");

                if (!part.All(c => char.IsLetterOrDigit(c) || c == '-'))
                    throw new ArgumentException(
                        "Invalid characters in email domain!");
            }

            string extension = domainParts[^1];

            if (extension.Length < 2 || !extension.All(char.IsLetter))
                throw new ArgumentException(
                    "Invalid email extension!");

            return email.ToLowerInvariant();
        }

        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(
                    "Password cannot be empty!");

            if (password.Length < 8)
                throw new ArgumentException(
                    "Password must contain at least 8 characters!");

            if (password.Length > 128)
                throw new ArgumentException(
                    "Password cannot exceed 128 characters!");

            if (!password.Any(char.IsUpper))
                throw new ArgumentException(
                    "Password must contain an uppercase letter!");

            if (!password.Any(char.IsLower))
                throw new ArgumentException(
                    "Password must contain a lowercase letter!");

            if (!password.Any(char.IsDigit))
                throw new ArgumentException(
                    "Password must contain a digit!");

            if (!password.Any(c =>
                char.IsPunctuation(c) || char.IsSymbol(c)))
            {
                throw new ArgumentException(
                    "Password must contain a special character!");
            }
        }

        public static void ValidateConfirmPassword(
            string password,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
                throw new ArgumentException(
                    "Confirm password cannot be empty!");

            if (password != confirmPassword)
                throw new ArgumentException(
                    "Passwords do not match!");
        }
    }
}
