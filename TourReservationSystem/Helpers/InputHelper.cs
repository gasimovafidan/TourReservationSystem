using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TourReservationSystem.Helpers
{
    public static class InputHelper
    {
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
    }
}
