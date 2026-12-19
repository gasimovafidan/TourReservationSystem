using System;
using System.Collections.Generic;
using System.Linq;
using TourReservationSystem.Application.Helpers;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.ConsoleApp.Helpers;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        private readonly IUserService _userService;

        public BookingController(
            IBookingService bookingService,
            ITourService tourService,
            IUserService userService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
            _userService = userService;
        }

        public void CreateBooking()
        {
            try
            {
                ConsoleHelper.Header("CREATE BOOKING");

                var tours = _tourService.GetAllTours()
                    .Where(t => t.StartDate.Date >= DateTime.Today)
                    .ToList();

                if (tours.Count == 0)
                {
                    ConsoleHelper.Warning(
                        "No upcoming tours found!");

                    return;
                }

                DisplayTours(tours);

                Tour tour;
                int availableSeats;

                while (true)
                {
                    tour = ReadExistingTour();

                    if (tour.StartDate.Date < DateTime.Today)
                    {
                        ConsoleHelper.Warning(
                            "Cannot book a past tour!");

                        continue;
                    }

                    availableSeats =
                        _tourService.GetAvailableSeats(tour.Id);

                    if (availableSeats <= 0)
                    {
                        ConsoleHelper.Warning(
                            "This tour is fully booked!");

                        continue;
                    }

                    break;
                }

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Selected tour:",
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Price per seat:",
                    $"{tour.Price:F2} AZN",
                    ConsoleColor.Yellow);

                ConsoleHelper.DisplayField(
                    "Available seats:",
                    availableSeats.ToString(),
                    ConsoleColor.Green);

                ConsoleHelper.Line();

                string customerName = ReadBookingCustomerName();

                int seatCount = InputHelper.ReadSeatCount(
                    "Seat count: ", availableSeats);

                decimal totalPrice = tour.Price * seatCount;

                ConsoleHelper.Header("BOOKING DETAILS");

                ConsoleHelper.DisplayField(
                    "Customer:",
                    customerName,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Tour:",
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Destination:",
                    tour.Destination);

                ConsoleHelper.DisplayField(
                    "Tour date:",
                    tour.StartDate.ToString("dd.MM.yyyy"));

                ConsoleHelper.DisplayField(
                    "Seat count:",
                    seatCount.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.DisplayField(
                    "Price per seat:",
                    $"{tour.Price:F2} AZN",
                    ConsoleColor.Yellow);

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "TOTAL PRICE:",
                    $"{totalPrice:F2} AZN",
                    ConsoleColor.Yellow);

                ConsoleHelper.Line();

                bool confirm = InputHelper.ReadConfirmation(
                    "Confirm booking?");

                if (!confirm)
                {
                    ConsoleHelper.Warning(
                        "Operation cancelled.");

                    return;
                }

                Booking booking = new Booking
                {
                    CustomerName = customerName,
                    TourId = tour.Id,
                    SeatCount = seatCount
                };

                _bookingService.CreateBooking(booking);

                ConsoleHelper.Line();

                ConsoleHelper.Success(
                    "Booking created successfully!");

                ConsoleHelper.DisplayField(
                    "Booking ID:",
                    booking.Id.ToString(),
                    ConsoleColor.Magenta);
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void UpdateBooking()
        {
            try
            {
                ConsoleHelper.Header("UPDATE BOOKING");

                var bookings = _bookingService.GetAllBookings();

                if (bookings.Count == 0)
                {
                    ConsoleHelper.Warning("No bookings found!");
                    return;
                }

                DisplayBookings(bookings);

                var existingBooking = ReadExistingBooking();

                if (existingBooking.Status == BookingStatus.Cancelled)
                {
                    ConsoleHelper.Warning(
                        "Cancelled booking cannot be updated!");

                    return;
                }

                var tour = _tourService.GetTourById(
                    existingBooking.TourId);

                if (tour.StartDate.Date < DateTime.Today)
                {
                    ConsoleHelper.Warning(
                        "Cannot update a booking for a past tour!");

                    return;
                }

                int availableSeats =
                    _tourService.GetAvailableSeats(
                        existingBooking.TourId);

                int maxSeats =
                    availableSeats + existingBooking.SeatCount;

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Customer:",
                    existingBooking.CustomerName,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Tour:",
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Total capacity:",
                    tour.Capacity.ToString());

                ConsoleHelper.DisplayField(
                    "Current seats:",
                    existingBooking.SeatCount.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.DisplayField(
                    "Available seats:",
                    availableSeats.ToString(),
                    availableSeats > 0
                        ? ConsoleColor.Green
                        : ConsoleColor.Red);

                ConsoleHelper.DisplayField(
                    "Maximum seats:",
                    maxSeats.ToString(),
                    ConsoleColor.Yellow);

                ConsoleHelper.Line();

                ConsoleHelper.Info(
                    "Press Enter to keep the current value.");

                Console.WriteLine();

                string customerName =
                    InputHelper.ReadUpdatedCustomerName(
                        existingBooking.CustomerName);

                int seatCount =
                    InputHelper.ReadUpdatedSeatCount(
                        existingBooking.SeatCount, maxSeats);

                if (customerName == existingBooking.CustomerName &&
                    seatCount == existingBooking.SeatCount)
                {
                    ConsoleHelper.Warning(
                        "No changes detected!");

                    return;
                }

                decimal oldTotalPrice =
                    BookingPriceCalculator.CalculateTotalPrice(
                        existingBooking);

                decimal newTotalPrice =
                    BookingPriceCalculator.CalculateUpdatedPrice(
                        existingBooking,
                        seatCount,
                        tour.Price);

                ConsoleHelper.Header("UPDATE SUMMARY");

                ConsoleHelper.DisplayField(
                    "New customer:",
                    customerName,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "New seat count:",
                    seatCount.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.DisplayField(
                    "Previous total:",
                    $"{oldTotalPrice:F2} AZN");

                ConsoleHelper.DisplayField(
                    "Current tour price:",
                    $"{tour.Price:F2} AZN",
                    ConsoleColor.Yellow);

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "NEW TOTAL PRICE:",
                    $"{newTotalPrice:F2} AZN",
                    ConsoleColor.Yellow);

                ConsoleHelper.Line();

                bool confirm = InputHelper.ReadConfirmation(
                    "Confirm update?");

                if (!confirm)
                {
                    ConsoleHelper.Warning("Update cancelled.");
                    return;
                }

                Booking updatedBooking = new Booking
                {
                    Id = existingBooking.Id,
                    CustomerName = customerName,
                    SeatCount = seatCount
                };

                _bookingService.UpdateBooking(updatedBooking);

                ConsoleHelper.Success(
                    "Booking updated successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void DeleteBooking()
        {
            try
            {
                ConsoleHelper.Header("DELETE BOOKING");

                var bookings = _bookingService.GetAllBookings();

                if (bookings.Count == 0)
                {
                    ConsoleHelper.Warning("No bookings found!");
                    return;
                }

                DisplayBookings(bookings);

                var booking = ReadExistingBooking();

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Booking ID:",
                    booking.Id.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.DisplayField(
                    "Selected customer:",
                    booking.CustomerName,
                    ConsoleColor.Cyan);

                ConsoleHelper.Line();

                ConsoleHelper.Warning(
                    "This booking will be removed from the list.");

                bool confirm = InputHelper.ReadConfirmation(
                    "Are you sure you want to delete this booking?");

                if (!confirm)
                {
                    ConsoleHelper.Warning("Deletion cancelled.");
                    return;
                }

                _bookingService.DeleteBooking(booking.Id);

                ConsoleHelper.Success(
                    "Booking deleted successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void CancelBooking()
        {
            try
            {
                ConsoleHelper.Header("CANCEL BOOKING");

                var existingBooking = ReadExistingBooking();

                if (existingBooking.Status == BookingStatus.Cancelled)
                {
                    ConsoleHelper.Warning(
                        "Booking is already cancelled!");

                    return;
                }

                DisplayBooking(existingBooking);

                ConsoleHelper.Warning(
                    "The reserved seats will become available again.");

                bool confirm = InputHelper.ReadConfirmation(
                    "Are you sure you want to cancel this booking?");

                if (!confirm)
                {
                    ConsoleHelper.Warning("Operation cancelled.");
                    return;
                }

                _bookingService.CancelBooking(existingBooking.Id);

                ConsoleHelper.Success(
                    "Booking cancelled successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void GetBookingById()
        {
            try
            {
                ConsoleHelper.Header("BOOKING DETAILS");

                var existingBooking = ReadExistingBooking();

                DisplayBooking(existingBooking);
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void GetAllBookings()
        {
            try
            {
                ConsoleHelper.Header("ALL BOOKINGS");

                var bookings = _bookingService.GetAllBookings();

                DisplayBookings(bookings);
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "Bookings could not be loaded.");
            }
        }

        public void GetBookingsByTour()
        {
            try
            {
                ConsoleHelper.Header("BOOKINGS BY TOUR");

                var tours = _tourService.GetAllTours();

                if (tours.Count == 0)
                {
                    ConsoleHelper.Warning("No tours found!");
                    return;
                }

                DisplayTours(tours);

                var tour = ReadExistingTour();

                var bookings =
                    _bookingService.GetBookingsByTour(tour.Id);

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Selected tour:",
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.Line();

                DisplayBookings(bookings);
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void SearchBookings()
        {
            try
            {
                ConsoleHelper.Header("SEARCH BOOKINGS");

                string customerName = InputHelper.ReadString(
                    "Enter customer name: ");

                var bookings =
                    _bookingService.SearchBookings(customerName);

                DisplayBookings(bookings);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void FilterBookings()
        {
            try
            {
                ConsoleHelper.Header("FILTER BOOKINGS");

                ConsoleHelper.Info(
                    "Press Enter to skip a filter.");

                Console.WriteLine();

                BookingStatus? bookingStatus =
                    InputHelper.ReadBookingStatus();

                ConsoleHelper.Line();

                ConsoleHelper.Info(
                    "Filter by booking creation date:");

                DateTime? startDate =
                    InputHelper.ReadOptionalDate(
                        "From date (dd.MM.yyyy): ");

                DateTime? endDate;

                while (true)
                {
                    endDate = InputHelper.ReadOptionalDate(
                        "To date (dd.MM.yyyy): ");

                    if (startDate.HasValue &&
                        endDate.HasValue &&
                        startDate.Value.Date > endDate.Value.Date)
                    {
                        ConsoleHelper.Error(
                            "End date cannot be earlier than start date!");

                        continue;
                    }

                    break;
                }

                ConsoleHelper.Line();

                ConsoleHelper.Info("Sort by seat count:");

                bool? sortAscending =
                    InputHelper.ReadSortOrder();

                var bookings = _bookingService.FilterBookings(
                    bookingStatus,
                    startDate,
                    endDate,
                    sortAscending);

                DisplayBookings(bookings);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        private void DisplayTours(List<Tour> tours)
        {
            ConsoleHelper.Info($"Tours found: {tours.Count}");

            foreach (var tour in tours)
            {
                ConsoleHelper.Line();

                ConsoleHelper.WriteColor(
                    $"   #{tour.Id}  ",
                    ConsoleColor.Magenta);

                ConsoleHelper.WriteLineColor(
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Destination:",
                    tour.Destination);

                ConsoleHelper.DisplayField(
                    "Date:",
                    tour.StartDate.ToString("dd.MM.yyyy"));

                ConsoleHelper.DisplayField(
                    "Price:",
                    $"{tour.Price:F2} AZN",
                    ConsoleColor.Yellow);
            }

            ConsoleHelper.Line();

            Console.WriteLine();
        }

        private void DisplayBookings(List<Booking> bookings)
        {
            if (bookings.Count == 0)
            {
                ConsoleHelper.Warning("No bookings found!");
                return;
            }

            Console.WriteLine();

            ConsoleHelper.Info(
                $"Bookings found: {bookings.Count}");

            foreach (var booking in bookings)
            {
                DisplayBooking(booking);
            }
        }

        private void DisplayBooking(Booking booking)
        {
            decimal totalPrice =
                BookingPriceCalculator.CalculateTotalPrice(booking);

            Console.WriteLine();

            ConsoleHelper.Line();

            ConsoleHelper.WriteColor(
                $"   #{booking.Id}  ",
                ConsoleColor.Magenta);

            ConsoleHelper.WriteLineColor(
                booking.CustomerName,
                ConsoleColor.Cyan);

            ConsoleHelper.Line();

            ConsoleHelper.DisplayField(
                "Tour ID:",
                booking.TourId.ToString(),
                ConsoleColor.Magenta);

            if (booking.Tour != null)
            {
                ConsoleHelper.DisplayField(
                    "Tour:",
                    booking.Tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Destination:",
                    booking.Tour.Destination);

                ConsoleHelper.DisplayField(
                    "Tour date:",
                    booking.Tour.StartDate.ToString("dd.MM.yyyy"));
            }

            ConsoleHelper.DisplayField(
                "Seat count:",
                booking.SeatCount.ToString(),
                ConsoleColor.Magenta);

            ConsoleHelper.DisplayField(
                "Booking date:",
                booking.CreatedAt.ToString("dd.MM.yyyy HH:mm"));

            ConsoleHelper.DisplayField(
                "Status:",
                booking.Status.ToString().ToUpperInvariant(),
                booking.Status == BookingStatus.Active
                    ? ConsoleColor.Green
                    : ConsoleColor.Red);

            ConsoleHelper.Line();

            ConsoleHelper.Info("   PRICE DETAILS");

            Console.WriteLine();

            foreach (var detail in booking.PriceDetails
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id))
            {
                decimal amount =
                    detail.SeatCount * detail.UnitPrice;

                ConsoleHelper.WriteColor(
                    $"   {detail.SeatCount} x ",
                    ConsoleColor.Magenta);

                ConsoleHelper.WriteColor(
                    $"{detail.UnitPrice:F2} AZN",
                    ConsoleColor.White);

                ConsoleHelper.WriteColor(
                    " = ",
                    ConsoleColor.DarkGray);

                ConsoleHelper.WriteLineColor(
                    $"{amount:F2} AZN",
                    ConsoleColor.Yellow);
            }

            Console.WriteLine();

            ConsoleHelper.Line();

            ConsoleHelper.DisplayField(
                "TOTAL PRICE:",
                $"{totalPrice:F2} AZN",
                ConsoleColor.Yellow);

            ConsoleHelper.Line();
        }

        private Booking ReadExistingBooking()
        {
            while (true)
            {
                try
                {
                    string input = InputHelper.ReadString(
                        "Enter booking ID (0 to cancel): ");

                    if (input == "0")
                        throw new OperationCanceledException();

                    if (!int.TryParse(input, out int id) || id <= 0)
                    {
                        ConsoleHelper.Error(
                            "Invalid booking ID!");

                        continue;
                    }

                    return _bookingService.GetBookingById(id);
                }
                catch (KeyNotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        private Tour ReadExistingTour()
        {
            while (true)
            {
                try
                {
                    string input = InputHelper.ReadString(
                        "Enter tour ID (0 to cancel): ");

                    if (input == "0")
                        throw new OperationCanceledException();

                    if (!int.TryParse(input, out int id) || id <= 0)
                    {
                        ConsoleHelper.Error("Invalid tour ID!");
                        continue;
                    }

                    return _tourService.GetTourById(id);
                }
                catch (KeyNotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        private string ReadBookingCustomerName()
        {
            string? fullName = _userService.CurrentUserFullName;

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                bool useRegisteredName =
                    InputHelper.ReadConfirmation(
                        $"Use your registered name ({fullName})?");

                if (useRegisteredName)
                {
                    ConsoleHelper.DisplayField(
                        "Customer name:",
                        fullName,
                        ConsoleColor.Cyan);

                    return fullName;
                }
            }

            return InputHelper.ReadCustomerName(
                "Enter customer name: ");
        }
    }
}