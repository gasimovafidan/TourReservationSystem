using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Helpers;
using TourReservationSystem.Application.Helpers;

namespace TourReservationSystem.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        private readonly IUserService _userService;
        public BookingController(IBookingService bookingService, ITourService tourService, IUserService userService )
        {
            _bookingService = bookingService;
            _tourService = tourService;
            _userService = userService;
        }

        public void CreateBooking()
        {
            try
            {
                Console.WriteLine("===CREATE BOOKING===");
                var tours = _tourService.GetAllTours().Where(t => t.StartDate.Date >= DateTime.Today).ToList();

                if (tours.Count == 0)
                {
                    Console.WriteLine("No upcoming tours found!");
                    return;
                }
                foreach (var item in tours)
                {
                    Console.WriteLine(
                        $"ID: {item.Id} | " +
                        $"Name: {item.Name} | " +
                        $"Destination: {item.Destination} | " +
                        $"Date: {item.StartDate:dd.MM.yyyy} | " +
                        $"Price: {item.Price:F2} AZN");
                }

                

                Tour tour;
                int availableSeats;

                while (true)
                {
                    tour = ReadExistingTour();

                    if (tour.StartDate.Date < DateTime.Today)
                    {
                        Console.WriteLine("Cannot book a past tour!");
                        continue;
                    }

                    availableSeats = _tourService.GetAvailableSeats(tour.Id);

                    if (availableSeats <= 0)
                    {
                        Console.WriteLine("This tour is fully booked!");
                        continue;
                    }

                    break;
                }

                Console.WriteLine($"Tour: {tour.Name}");
                Console.WriteLine($"Price per seat: {tour.Price:F2} AZN");
                Console.WriteLine($"Available seats: {availableSeats}");

                string customerName = ReadBookingCustomerName();

                int seatCount = InputHelper.ReadSeatCount("Seat count: ", availableSeats);

                

                decimal totalPrice = tour.Price * seatCount;

                Console.WriteLine("--- BOOKING DETAILS ---");
                Console.WriteLine($"Customer: {customerName}");
                Console.WriteLine($"Tour: {tour.Name}");
                Console.WriteLine($"Seat count: {seatCount}");
                Console.WriteLine($"Total price: {totalPrice:F2} AZN");

                bool confirm = InputHelper.ReadConfirmation("Confirm booking?");

                if (!confirm)
                {
                    Console.WriteLine("Operation cancelled.");
                    return;
                }

                Booking booking = new Booking
                {
                    CustomerName = customerName,
                    TourId = tour.Id,
                    SeatCount = seatCount
                };

                _bookingService.CreateBooking(booking);

                Console.WriteLine("Booking created successfully!");
                Console.WriteLine($"Booking ID: {booking.Id}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void UpdateBooking()
        {
            try
            {
                Console.WriteLine("=== UPDATE BOOKING ===");

                var bookings = _bookingService.GetAllBookings();

                if (bookings.Count == 0)
                {
                    Console.WriteLine("No bookings found!");
                    return;
                }

                DisplayBookings(bookings);

                var existingBooking = ReadExistingBooking();

                if (existingBooking.Status == BookingStatus.Cancelled)
                {
                    Console.WriteLine(
                        "Cancelled booking cannot be updated!");
                    return;
                }

                var tour = _tourService.GetTourById(
                    existingBooking.TourId);

                if (tour.StartDate.Date < DateTime.Today)
                {
                    Console.WriteLine(
                        "Cannot update a booking for a past tour!");
                    return;
                }

                int availableSeats =
                    _tourService.GetAvailableSeats(
                        existingBooking.TourId);

                int maxSeats =
                    availableSeats + existingBooking.SeatCount;

                Console.WriteLine("Press Enter to keep the current value.");

                Console.WriteLine($"Total capacity: {tour.Capacity}");

                Console.WriteLine(
                    $"Current booking seats: {existingBooking.SeatCount}");

                Console.WriteLine(
                    $"Available seats: {availableSeats}");

                Console.WriteLine(
                    $"Maximum seat count for this booking: {maxSeats}");

                string customerName =
                    InputHelper.ReadUpdatedCustomerName(
                        existingBooking.CustomerName);

                int seatCount =
                    InputHelper.ReadUpdatedSeatCount(
                        existingBooking.SeatCount, maxSeats);

                if (customerName == existingBooking.CustomerName &&
                    seatCount == existingBooking.SeatCount)
                {
                    Console.WriteLine("No changes detected!");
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

                Console.WriteLine(
                    $"Previous total price: {oldTotalPrice:F2} AZN");

                Console.WriteLine(
                    $"Current tour price: {tour.Price:F2} AZN");

                Console.WriteLine(
                    $"New total price: {newTotalPrice:F2} AZN");

                Console.WriteLine($"New customer: {customerName}");
                Console.WriteLine($"New seat count: {seatCount}");

                bool confirm = InputHelper.ReadConfirmation(
                    "Confirm update?");

                if (!confirm)
                {
                    Console.WriteLine("Update cancelled.");
                    return;
                }

                Booking updatedBooking = new Booking
                {
                    Id = existingBooking.Id,
                    CustomerName = customerName,
                    SeatCount = seatCount
                };

                _bookingService.UpdateBooking(updatedBooking);

                Console.WriteLine("Booking updated successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void DeleteBooking()
        {
            try
            {
                Console.WriteLine("\n=== DELETE BOOKING ===");

                var bookings = _bookingService.GetAllBookings();

                if (bookings.Count == 0)
                {
                    Console.WriteLine("No bookings found!");
                    return;
                }

                DisplayBookings(bookings);

                var booking = ReadExistingBooking();

                Console.WriteLine(
                    $"Selected customer: {booking.CustomerName}");

                bool confirm = InputHelper.ReadConfirmation(
                    "Are you sure you want to delete this booking?");

                if (!confirm)
                {
                    Console.WriteLine("Deletion cancelled.");
                    return;
                }

                _bookingService.DeleteBooking(booking.Id);

                Console.WriteLine("Booking deleted successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void CancelBooking()
        {
            try
            {
                Console.WriteLine("===CANCEL BOOKING===");
                var existingBooking = ReadExistingBooking();

                int id = existingBooking.Id;

                if (existingBooking.Status == BookingStatus.Cancelled)
                {
                    Console.WriteLine("Booking is already cancelled!");
                    return;
                }

                DisplayBooking(existingBooking);

                bool confirm = InputHelper.ReadConfirmation("Are you sure you want to cancel this booking?");

                if (!confirm)
                {
                    Console.WriteLine("Operation cancelled.");
                    return;
                }

                _bookingService.CancelBooking(id);

                Console.WriteLine("Booking cancelled successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void GetBookingById()
        {
            try
            {
                var existingBooking = ReadExistingBooking();

                int id = existingBooking.Id;

                DisplayBooking(existingBooking);
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void GetAllBookings()
        {
            try
            {
                Console.WriteLine("===ALL BOOKINGS===");
                var bookings = _bookingService.GetAllBookings();
                DisplayBookings(bookings);
            }
            catch (Exception)
            {
                Console.WriteLine("Bookings could not be loaded.");
            }
        }

        public void GetBookingsByTour()
        {
            try
            {
                Console.WriteLine("=== BOOKINGS BY TOUR ===");

                var tours = _tourService.GetAllTours();

                if (tours.Count == 0)
                {
                    Console.WriteLine("No tours found!");
                    return;
                }

                foreach (var item in tours)
                {
                    Console.WriteLine(
                        $"ID: {item.Id} | " +
                        $"Name: {item.Name} | " +
                        $"Destination: {item.Destination} | " +
                        $"Date: {item.StartDate:dd.MM.yyyy} | " +
                        $"Price: {item.Price:F2} AZN");
                }

                var tour = ReadExistingTour();

                var bookings =
                    _bookingService.GetBookingsByTour(tour.Id);

                Console.WriteLine($"Selected tour: {tour.Name}");

                DisplayBookings(bookings);
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void SearchBookings()
        {
            try
            {
                Console.WriteLine("=== SEARCH BOOKINGS ===");

                string customerName = InputHelper.ReadString("Enter customer name: ");

                var bookings = _bookingService.SearchBookings(customerName);

                DisplayBookings(bookings);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void FilterBookings()
        {
            try
            {
                Console.WriteLine("=== FILTER BOOKINGS ===");
                Console.WriteLine("Press Enter to skip a filter");

                BookingStatus? bookingStatus = InputHelper.ReadBookingStatus();

                DateTime? startDate = InputHelper.ReadOptionalDate("Start date (dd.MM.yyyy): ");

                DateTime? endDate;

                while (true)
                {
                    endDate = InputHelper.ReadOptionalDate("End date (dd.MM.yyyy): ");

                    if (startDate.HasValue && endDate.HasValue && startDate.Value.Date > endDate.Value.Date)
                    {
                        Console.WriteLine("End date cannot be earlier than start date!");
                        continue;
                    }

                    break;
                }

                Console.WriteLine("Sort by seat count:");

                bool? sortAscending = InputHelper.ReadSortOrder();

                var bookings = _bookingService.FilterBookings(bookingStatus, startDate, endDate, sortAscending);

                DisplayBookings(bookings);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }



        private void DisplayBookings(List<Booking> bookings)
        {
            if (bookings.Count == 0)
            {
                Console.WriteLine("No bookings found!");
                return;
            }

            foreach (var booking in bookings)
            {
                DisplayBooking(booking);
            }
        }

        private void DisplayBooking(Booking booking)
        {
            decimal totalPrice =
                BookingPriceCalculator.CalculateTotalPrice(booking);

            Console.WriteLine("--------------------------------");

            Console.WriteLine($"Booking ID: {booking.Id}");

            Console.WriteLine(
                $"Customer: {booking.CustomerName}");

            Console.WriteLine($"Tour ID: {booking.TourId}");

            if (booking.Tour != null)
            {
                Console.WriteLine($"Tour: {booking.Tour.Name}");

                Console.WriteLine(
                    $"Destination: {booking.Tour.Destination}");

                Console.WriteLine(
                    $"Tour date: {booking.Tour.StartDate:dd.MM.yyyy}");
            }

            Console.WriteLine(
                $"Seat count: {booking.SeatCount}");

            Console.WriteLine("Price details:");

            foreach (var detail in booking.PriceDetails
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id))
            {
                decimal amount =
                    detail.SeatCount * detail.UnitPrice;

                Console.WriteLine(
                    $"{detail.SeatCount} x {detail.UnitPrice:F2} AZN" +
                    $" = {amount:F2} AZN");
            }

            Console.WriteLine($"Total price: {totalPrice:F2} AZN");

            Console.WriteLine($"Status: {booking.Status}");

            Console.WriteLine(
                $"Booking date: {booking.CreatedAt:dd.MM.yyyy HH:mm}");

            Console.WriteLine("--------------------------------");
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
                        Console.WriteLine("Invalid booking ID!");
                        continue;
                    }

                    return _bookingService.GetBookingById(id);
                }
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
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
                        Console.WriteLine("Invalid tour ID!");
                        continue;
                    }

                    return _tourService.GetTourById(id);
                }
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }


        private string ReadBookingCustomerName()
        {
            string? fullName = _userService.CurrentUserFullName;

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                bool useRegisteredName = InputHelper.ReadConfirmation(
                    $"Use your registered name ({fullName})?");

                if (useRegisteredName)
                {
                    Console.WriteLine($"Customer name: {fullName}");
                    return fullName;
                }
            }

            return InputHelper.ReadCustomerName(
                "Enter customer name: ");
        }
    }
}
