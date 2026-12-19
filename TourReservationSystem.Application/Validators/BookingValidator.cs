using System;
using System.Collections.Generic;
using System.Text;

namespace TourReservationSystem.Application.Validators
{
    public static class BookingValidator
    {
        public static string ValidateCustomerName(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException(
                    "Customer name cannot be empty!");

            string[] parts = customerName.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new ArgumentException(
                    "Enter customer's first and last name!");

            customerName = string.Join(" ", parts);

            if (customerName.Length > 100)
                throw new ArgumentException(
                    "Customer name cannot exceed 100 characters!");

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
                            "Invalid characters in customer name!");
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

            return customerName;
        }

        public static int ValidateSeatCount(int seatCount)
        {
            if (seatCount <= 0)
                throw new ArgumentException(
                    "Seat count must be greater than zero!");

            return seatCount;
        }

        public static int ValidateTourId(int tourId)
        {
            if (tourId <= 0)
                throw new ArgumentException(
                    "Invalid tour ID!");

            return tourId;
        }

        public static int ValidateBookingId(int bookingId)
        {
            if (bookingId <= 0)
                throw new ArgumentException(
                    "Invalid booking ID!");

            return bookingId;
        }
    }
}
