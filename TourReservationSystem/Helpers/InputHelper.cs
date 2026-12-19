using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TourReservationSystem.Application.Validators;
using TourReservationSystem.ConsoleApp.Helpers;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Helpers
{
    public static class InputHelper
    {
        public static T ReadMenuOption<T>() where T : struct, Enum
        {
            while (true)
            {
                ConsoleHelper.Input("Select an option: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (int.TryParse(input, out int choice) &&
                    Enum.IsDefined(typeof(T), choice))
                {
                    return (T)Enum.ToObject(typeof(T), choice);
                }

                ConsoleHelper.Error("Invalid selection! Try again.");
            }
        }
        public static string ReadString(string message)
        {
            while(true)
            {
                ConsoleHelper.Input(message);
                string? input= Console.ReadLine();

                if(input == null)
                {
                    throw new OperationCanceledException();
                }
                if(!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                ConsoleHelper.Error("Input cannot be empty!");
            }
        }


        public static int ReadPositiveInt(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException();
                }


                if (int.TryParse(input, out int result) && result > 0)
                {
                    return result;

                }

                ConsoleHelper.Error("Enter a positive integer!");
            }
        }

        public static decimal ReadPositiveDecimal(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException();
                }


                input = input.Trim().Replace(',', '.');

                if (decimal.TryParse(
                    input,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal result) &&
                    result > 0 &&
                    result == decimal.Round(result, 2))
                {
                    return result;
                }

                ConsoleHelper.Error("Enter a valid positive price!");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException();

                }

                if (DateTime.TryParseExact(
                    input.Trim(),
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                ConsoleHelper.Error(
                    "Invalid date! Use dd.MM.yyyy format.");
            }
        }

        public static bool ReadConfirmation(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message + " (y/n): ");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException();
                }

                input = input.Trim().ToLowerInvariant();

                if (input == "y")
                {
                    return true;
                }

                if (input == "n")
                {
                    return false;
                }


                ConsoleHelper.Error("Enter y or n!");
            }
        }

        public static string? ReadOptionalString(string message)
        {
            ConsoleHelper.Input(message);

            string? input = Console.ReadLine();

            if (input == null)
                throw new OperationCanceledException();

            if (string.IsNullOrWhiteSpace(input))
                return null;

            return input.Trim();
        }


        public static decimal? ReadOptionalDecimal(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message);

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                input = input.Trim().Replace(',', '.');

                if (decimal.TryParse(
                    input,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal result) &&
                    result >= 0 &&
                    result <= 9999999999999999.99m &&
                    result == decimal.Round(result, 2))
                {
                    return result;
                }

                ConsoleHelper.Error("Enter a valid non-negative price!");
            }
        }



        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message);

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (DateTime.TryParseExact(
                    input.Trim(),
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                ConsoleHelper.Error("Invalid date! Use dd.MM.yyyy format.");
            }
        }

        public static bool? ReadSortOrder()
        {
            while (true)
            {
                ConsoleHelper.MenuItem("1", "Ascending");
                ConsoleHelper.MenuItem("2", "Descending");
                ConsoleHelper.Info("[Enter] Skip sorting");

                ConsoleHelper.Input("Select sorting: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                switch (input.Trim())
                {
                    case "1":
                        return true;

                    case "2":
                        return false;

                    case "":
                        return null;

                    default:
                        ConsoleHelper.Error("Invalid selection! Try again.");
                        break;
                }
            }
        }



        public static BookingStatus? ReadBookingStatus()
        {
            while (true)
            {
                ConsoleHelper.MenuItem("1", "Active");
                ConsoleHelper.MenuItem("2", "Cancelled");
                ConsoleHelper.Info("[Enter] All statuses");

                ConsoleHelper.Input("Select booking status: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                switch (input.Trim())
                {
                    case "1":
                        return BookingStatus.Active;

                    case "2":
                        return BookingStatus.Cancelled;

                    case "":
                        return null;

                    default:
                        ConsoleHelper.Error("Invalid selection! Try again.");
                        break;
                }
            }
        }


        public static string ReadPassword(string message)
        {
            while (true)
            {
                ConsoleHelper.Input(message);

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                {
                    ConsoleHelper.Error("Password cannot be empty!");
                    continue;
                }

                return input;
            }
        }

        public static DateTime ReadTourDate(string message)
        {
            while (true)
            {
                try
                {
                    DateTime date = ReadDate(message);

                    return TourValidator.ValidateStartDate(date);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static string ReadTourName(string message)
        {
            while (true)
            {
                try
                {
                    string name = ReadString(message);

                    return TourValidator.ValidateTourName(name);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static string ReadDestination(string message)
        {
            while (true)
            {
                try
                {
                    string destination = ReadString(message);

                    return TourValidator.ValidateDestination(destination);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        public static decimal ReadTourPrice(string message)
        {
            while (true)
            {
                try
                {
                    decimal price = ReadPositiveDecimal(message);

                    return TourValidator.ValidatePrice(price);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        public static int ReadCapacity(string message, int minimumCapacity = 1)
        {
            while (true)
            {
                ConsoleHelper.Input(message);

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                {
                    ConsoleHelper.Error("Capacity cannot be empty!");
                    continue;
                }

                input = input.Trim();

                if (!input.All(c => c >= '0' && c <= '9'))
                {
                    ConsoleHelper.Error("Capacity must contain only digits!");
                    continue;
                }

                if (!int.TryParse(input, out int capacity))
                {
                    ConsoleHelper.Error("Capacity is too large!");
                    continue;
                }

                if (capacity <= 0)
                {
                    ConsoleHelper.Error("Capacity must be greater than zero!");
                    continue;
                }

                if (capacity < minimumCapacity)
                {
                    ConsoleHelper.Error(
                        $"Capacity cannot be less than {minimumCapacity}!");

                    continue;
                }

                return capacity;
            }
        }

        public static string ReadCustomerName(string message)
        {
            while (true)
            {
                try
                {
                    string customerName = ReadString(message);

                    return BookingValidator
                        .ValidateCustomerName(customerName);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        public static int ReadSeatCount(string message, int maxSeats)
        {
            if (maxSeats <= 0)
                throw new InvalidOperationException(
                    "No available seats!");

            while (true)
            {
                try
                {
                    int seatCount = ReadPositiveInt(message);

                    BookingValidator.ValidateSeatCount(seatCount);

                    if (seatCount > maxSeats)
                    {
                        ConsoleHelper.Error(
                            $"Maximum allowed seat count is {maxSeats}!");

                        continue;
                    }

                    return seatCount;
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }



        public static string ReadUpdatedTourName(string currentName)
        {
            while (true)
            {
                try
                {
                    string? input = ReadOptionalString(
                        $"New tour name [{currentName}]: ");

                    if (input == null)
                        return currentName;

                    return TourValidator.ValidateTourName(input);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static string ReadUpdatedDestination(string currentDestination)
        {
            while (true)
            {
                try
                {
                    string? input = ReadOptionalString(
                        $"New destination [{currentDestination}]: ");

                    if (input == null)
                        return currentDestination;

                    return TourValidator.ValidateDestination(input);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static DateTime ReadUpdatedTourDate(DateTime currentDate)
        {
            while (true)
            {
                try
                {
                    DateTime? input = ReadOptionalDate(
                        $"New date [{currentDate:dd.MM.yyyy}]: ");

                    if (!input.HasValue)
                        return currentDate;

                    return TourValidator.ValidateStartDate(input.Value);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static decimal ReadUpdatedPrice(decimal currentPrice)
        {
            while (true)
            {
                try
                {
                    decimal? input = ReadOptionalDecimal(
                        $"New price [{currentPrice:F2}]: ");

                    if (!input.HasValue)
                        return currentPrice;

                    return TourValidator.ValidatePrice(input.Value);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static int ReadUpdatedCapacity(int currentCapacity, int reservedSeats)
        {
            while (true)
            {
                ConsoleHelper.Input($"New capacity [{currentCapacity}]: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return currentCapacity;

                input = input.Trim();

                if (!input.All(c => c >= '0' && c <= '9'))
                {
                    ConsoleHelper.Error(
                        "Capacity must contain only digits!");
                    continue;
                }

                if (!int.TryParse(input, out int capacity))
                {
                    ConsoleHelper.Error("Capacity is too large!");
                    continue;
                }

                if (capacity <= 0)
                {
                    ConsoleHelper.Error(
                        "Capacity must be greater than zero!");
                    continue;
                }

                if (capacity < reservedSeats)
                {
                    ConsoleHelper.Error(
                        $"Capacity cannot be less than {reservedSeats}!");
                    continue;
                }

                return capacity;
            }
        }


        public static string ReadUpdatedCustomerName(string currentName)
        {
            while (true)
            {
                try
                {
                    string? input = ReadOptionalString(
                        $"New customer name [{currentName}]: ");

                    if (input == null)
                        return currentName;

                    return BookingValidator.ValidateCustomerName(input);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }


        public static int ReadUpdatedSeatCount(int currentSeatCount, int maxSeats)
        {
            while (true)
            {
                ConsoleHelper.Input($"New seat count [{currentSeatCount}]: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return currentSeatCount;

                input = input.Trim();

                if (!input.All(c => c >= '0' && c <= '9'))
                {
                    ConsoleHelper.Error(
                        "Seat count must contain only digits!");
                    continue;
                }

                if (!int.TryParse(input, out int seatCount))
                {
                    ConsoleHelper.Error("Seat count is too large!");
                    continue;
                }

                if (seatCount <= 0)
                {
                    ConsoleHelper.Error(
                        "Seat count must be greater than zero!");
                    continue;
                }

                if (seatCount > maxSeats)
                {
                    ConsoleHelper.Error(
                        $"Maximum allowed seat count is {maxSeats}!");
                    continue;
                }

                return seatCount;
            }
        }



    }
}
