using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        public BookingController(IBookingService bookingService, ITourService tourService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
        }

        public void CreateBooking()
        {
            try
            {
                Console.WriteLine("===CREATE BOOKING");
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

                int tourId = InputHelper.ReadPositiveInt("Enter tour ID: ");

                var tour = _tourService.GetTourById(tourId);

                if (tour.StartDate.Date < DateTime.Today)
                {
                    Console.WriteLine("Cannot book a past tour!");
                    return;
                }

                int availableSeats =
                    _tourService.GetAvailableSeats(tourId);

                if (availableSeats <= 0)
                {
                    Console.WriteLine("No available seats!");
                    return;
                }

                Console.WriteLine($"Tour: {tour.Name}");
                Console.WriteLine($"Price per seat: {tour.Price:F2} AZN");
                Console.WriteLine($"Available seats: {availableSeats}");

                string customerName = InputHelper.ReadString("Customer name: ");

                int seatCount;

                while (true)
                {
                    seatCount = InputHelper.ReadPositiveInt("Seat count: ");

                    if (seatCount > availableSeats)
                    {
                        Console.WriteLine($"Only {availableSeats} seats are available!");
                        continue;
                    }

                    break;
                }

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
                    TourId = tourId,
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
                Console.WriteLine("===UPDATE BOOKING===");
                int id = InputHelper.ReadPositiveInt("Enter booking ID:");
                var existingBooking = _bookingService.GetBookingById(id);
                if (existingBooking.Status == BookingStatus.Cancelled)
                {
                    Console.WriteLine("Cancelled booking cannot be updated!");
                    return;
                }


                var tour = _tourService.GetTourById(existingBooking.TourId);

                if (tour.StartDate.Date < DateTime.Today)
                {
                    Console.WriteLine("Cannot update a booking for a past tour!");
                    return;
                }

                DisplayBooking(existingBooking);

                int availableSeats = _tourService.GetAvailableSeats(existingBooking.TourId);

                int maxSeats = availableSeats + existingBooking.SeatCount;

                if (maxSeats <= 0)
                {
                    Console.WriteLine("No seats available for update!");
                    return;
                }

                Console.WriteLine($"Maximum seat count: {maxSeats}");

                string customerName = InputHelper.ReadString("New customer name: ");

                int seatCount;

                while (true)
                {
                    seatCount = InputHelper.ReadPositiveInt("New seat count: ");

                    if (seatCount > maxSeats)
                    {
                        Console.WriteLine($"Maximum allowed seat count is {maxSeats}!");
                        continue;
                    }

                    break;
                }

                if (customerName == existingBooking.CustomerName && seatCount == existingBooking.SeatCount)
                {
                    Console.WriteLine("No changes detected!");
                    return;
                }

                decimal totalPrice = existingBooking.PriceAtBooking * seatCount;

                Console.WriteLine($"New total price: {totalPrice:F2} AZN");

                bool confirm = InputHelper.ReadConfirmation("Confirm update?");

                if (!confirm)
                {
                    Console.WriteLine("Update cancelled.");
                    return;
                }

                Booking updatedBooking = new Booking
                {
                    Id = id,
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
                Console.WriteLine("===DELETE BOOKING===");
                int id = InputHelper.ReadPositiveInt("Enter booking ID: ");

                var booking = _bookingService.GetBookingById(id);

                DisplayBooking(booking);

                bool confirm = InputHelper.ReadConfirmation("Are you sure you want to delete this booking?");

                if (!confirm)
                {
                    Console.WriteLine("Deletion cancelled.");
                    return;
                }

                _bookingService.DeleteBooking(id);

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
                int bookingId = InputHelper.ReadPositiveInt("Enter booking ID: ");

                var booking = _bookingService.GetBookingById(bookingId);

                if (booking.Status == BookingStatus.Cancelled)
                {
                    Console.WriteLine("Booking is already cancelled!");
                    return;
                }

                DisplayBooking(booking);

                bool confirm = InputHelper.ReadConfirmation("Are you sure you want to cancel this booking?");

                if (!confirm)
                {
                    Console.WriteLine("Operation cancelled.");
                    return;
                }

                _bookingService.CancelBooking(bookingId);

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
                int id = InputHelper.ReadPositiveInt("Enter booking ID: ");

                var booking = _bookingService.GetBookingById(id);

                DisplayBooking(booking);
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
                Console.WriteLine("===BOOKINGS BY TOUR===");
                int tourId = InputHelper.ReadPositiveInt("Enter tour ID:");
                var bookings =_bookingService.GetBookingsByTour(tourId);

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
            decimal totalPrice = booking.PriceAtBooking * booking.SeatCount;

            Console.WriteLine("--------------------------------");

            Console.WriteLine($"Booking ID: {booking.Id}");
            Console.WriteLine($"Customer: {booking.CustomerName}");
            Console.WriteLine($"Tour ID: {booking.TourId}");

            if (booking.Tour != null)
            {
                Console.WriteLine($"Tour: {booking.Tour.Name}");

                Console.WriteLine($"Destination: {booking.Tour.Destination}");

                Console.WriteLine($"Tour date: {booking.Tour.StartDate:dd.MM.yyyy}");
            }

            Console.WriteLine($"Seat count: {booking.SeatCount}");

            Console.WriteLine($"Price per seat: {booking.PriceAtBooking:F2} AZN");

            Console.WriteLine($"Total price: {totalPrice:F2} AZN");
            Console.WriteLine($"Status: {booking.Status}");

            Console.WriteLine($"Booking date: {booking.CreatedAt:dd.MM.yyyy HH:mm}");

            Console.WriteLine("--------------------------------");
        }
    }
}
