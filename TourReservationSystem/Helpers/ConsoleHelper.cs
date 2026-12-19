using System;

namespace TourReservationSystem.ConsoleApp.Helpers
{
    public static class ConsoleHelper
    {
        public static void WriteColor(
            string message,
            ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ResetColor();
        }

        public static void WriteLineColor(
            string message,
            ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Success(string message)
        {
            WriteLineColor($"[+] {message}", ConsoleColor.Green);
        }

        public static void Error(string message)
        {
            WriteLineColor($"[!] {message}", ConsoleColor.Red);
        }

        public static void Warning(string message)
        {
            WriteLineColor($"[!] {message}", ConsoleColor.DarkYellow);
        }

        public static void Info(string message)
        {
            WriteLineColor(message, ConsoleColor.Cyan);
        }

        public static void Input(string message)
        {
            WriteColor(message, ConsoleColor.Yellow);
        }

        public static void Line()
        {
            WriteLineColor(
                "──────────────────────────────────────────────────",
                ConsoleColor.DarkGray);
        }

        public static void Header(string title)
        {
            Console.WriteLine();

            WriteLineColor(
                "╔════════════════════════════════════════════════╗",
                ConsoleColor.Cyan);

            int space = 48 - title.Length;
            int left = space / 2;
            int right = space - left;

            WriteColor("║", ConsoleColor.Cyan);

            WriteColor(
                new string(' ', Math.Max(0, left)) +
                title +
                new string(' ', Math.Max(0, right)),
                ConsoleColor.White);

            WriteLineColor("║", ConsoleColor.Cyan);

            WriteLineColor(
                "╚════════════════════════════════════════════════╝",
                ConsoleColor.Cyan);

            Console.WriteLine();
        }

        public static void MenuItem(string number, string text)
        {
            WriteColor($"   [{number}] ", ConsoleColor.Magenta);
            WriteLineColor(text, ConsoleColor.White);
        }

        public static void BackItem(string text)
        {
            Console.WriteLine();

            WriteColor("   [0] ", ConsoleColor.DarkYellow);
            WriteLineColor(text, ConsoleColor.DarkYellow);

            Console.WriteLine();
        }

        public static void DisplayField(
            string label,
            string value,
            ConsoleColor valueColor = ConsoleColor.White)
        {
            WriteColor($"   {label,-20}", ConsoleColor.DarkGray);
            WriteLineColor(value, valueColor);
        }
    }
}