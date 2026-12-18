using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Helpers
{
    public static class InputHelper
    {
        public static T ReadMenuOption<T>() where T : struct, Enum
        {
            while (true)
            {
                Console.Write("Select an option: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (int.TryParse(input, out int choice) &&
                    Enum.IsDefined(typeof(T), choice))
                {
                    return (T)Enum.ToObject(typeof(T), choice);
                }

                Console.WriteLine("Invalid selection! Try again.");
            }
        }
        public static string ReadString(string message)
        {
            while(true)
            {
                Console.Write(message);
                string? input= Console.ReadLine();

                if(input == null)
                {
                    throw new OperationCanceledException();
                }
                if(!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Input cannot be empty!");
            }
        }


        public static int ReadPositiveInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException();
                }


                if (int.TryParse(input, out int result) && result > 0)
                {
                    return result;

                }

                Console.WriteLine("Enter a positive integer!");
            }
        }

        public static decimal ReadPositiveDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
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

                Console.WriteLine("Enter a valid positive price!");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);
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

                Console.WriteLine(
                    "Invalid date! Use dd.MM.yyyy format.");
            }
        }

        public static bool ReadConfirmation(string message)
        {
            while (true)
            {
                Console.Write(message + " (y/n): ");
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
                    

                Console.WriteLine("Enter y or n!");
            }
        }

        public static string? ReadOptionalString(string message)
        {
            Console.Write(message);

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
                Console.Write(message);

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

                Console.WriteLine("Enter a valid non-negative price!");
            }
        }



        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                Console.Write(message);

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

                Console.WriteLine("Invalid date! Use dd.MM.yyyy format.");
            }
        }

        public static bool? ReadSortOrder()
        {
            while (true)
            {
                Console.WriteLine("1. Ascending");
                Console.WriteLine("2. Descending");
                Console.WriteLine("Enter. Skip sorting");

                Console.Write("Select sorting: ");

                string? input = Console.ReadLine();

                if (input == null)
                    throw new OperationCanceledException();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                switch (input.Trim())
                {
                    case "1":
                        return true;

                    case "2":
                        return false;

                    default:
                        Console.WriteLine("Invalid selection!");
                        break;
                }
            }
        }



        public static BookingStatus? ReadBookingStatus()
        {
            while (true)
            {
                Console.WriteLine("1. Active");
                Console.WriteLine("2. Cancelled");
                Console.WriteLine("Enter. All statuses");

                Console.Write("Select booking status: ");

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
                        Console.WriteLine("Invalid selection! Try again.");
                        break;
                }
            }
        }


        public static string ReadPassword(string message)
        {
            while (true)
            {
                Console.Write(message);

                StringBuilder password = new StringBuilder();

                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        break;
                    }

                    if (key.Key == ConsoleKey.Backspace)
                    {
                        if (password.Length > 0)
                        {
                            password.Length--;
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        password.Append(key.KeyChar);
                        Console.Write("*");
                    }
                }

                if (!string.IsNullOrWhiteSpace(password.ToString()))
                    return password.ToString();

                Console.WriteLine("Password cannot be empty!");
            }
        }

    }
}
