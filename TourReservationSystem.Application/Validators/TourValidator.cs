using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Validators
{
    public static class TourValidator
    {
        public static string ValidateTourName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Tour name cannot be empty!");

            name = string.Join(" ", name.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));

            if (name.Length > 100)
                throw new ArgumentException(
                    "Tour name cannot exceed 100 characters!");

            if (!name.Any(char.IsLetter))
                throw new ArgumentException(
                    "Tour name must contain at least one letter!");

            return name;
        }

        public static string ValidateDestination(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                throw new ArgumentException(
                    "Destination cannot be empty!");

            destination = string.Join(" ", destination.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));

            if (destination.Length < 2)
                throw new ArgumentException(
                    "Destination must contain at least 2 characters!");

            if (destination.Length > 150)
                throw new ArgumentException(
                    "Destination cannot exceed 150 characters!");

            if (!char.IsLetter(destination[0]) ||
                !char.IsLetter(destination[^1]))
            {
                throw new ArgumentException(
                    "Destination must start and end with a letter!");
            }

            for (int i = 0; i < destination.Length; i++)
            {
                char c = destination[i];

                if (char.IsLetter(c) || c == ' ')
                    continue;

                if (c != '-' && c != '\'' && c != ',')
                {
                    throw new ArgumentException(
                        "Destination contains invalid characters!");
                }

                if (!char.IsLetter(destination[i - 1]))
                {
                    throw new ArgumentException(
                        "Invalid special character position!");
                }

                if (c == ',')
                {
                    if (destination[i + 1] == ' ')
                    {
                        if (i + 2 >= destination.Length ||
                            !char.IsLetter(destination[i + 2]))
                        {
                            throw new ArgumentException(
                                "Invalid comma position!");
                        }
                    }
                    else if (!char.IsLetter(destination[i + 1]))
                    {
                        throw new ArgumentException(
                            "Invalid comma position!");
                    }
                }
                else if (!char.IsLetter(destination[i + 1]))
                {
                    throw new ArgumentException(
                        "Invalid special character position!");
                }
            }

            return destination;
        }

        public static DateTime ValidateStartDate(DateTime startDate)
        {
            if (startDate.Date < DateTime.Today)
                throw new ArgumentException(
                    "Tour date cannot be in the past!");

            return startDate.Date;
        }

        public static decimal ValidatePrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException(
                    "Price must be greater than zero!");

            if (price > 9999999999999999.99m)
                throw new ArgumentException(
                    "Price is too large!");

            if (price != decimal.Round(price, 2))
                throw new ArgumentException(
                    "Price can have at most 2 decimal places!");

            return price;
        }

        public static int ValidateCapacity(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException(
                    "Capacity must be greater than zero!");

            return capacity;
        }

        public static void ValidateTour(Tour tour)
        {
            ArgumentNullException.ThrowIfNull(tour);

            tour.Name = ValidateTourName(tour.Name);
            tour.Destination = ValidateDestination(tour.Destination);
            tour.StartDate = ValidateStartDate(tour.StartDate);
            tour.Price = ValidatePrice(tour.Price);
            tour.Capacity = ValidateCapacity(tour.Capacity);
        }
    }
}
