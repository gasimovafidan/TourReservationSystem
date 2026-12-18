using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Application.Services
{
    public class BookingService:IBookingService
    {
        private readonly ITourRepository _tourRepository;
        private readonly IBookingRepository _bookingRepository;

        public BookingService(ITourRepository tourRepository, IBookingRepository bookingRepository)
        {
            _tourRepository = tourRepository;
            _bookingRepository = bookingRepository;
        }

        public void CancelBooking(int bookingId)
        {
            if (bookingId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(bookingId), "Invalid booking ID!");

            _bookingRepository.CancelBooking(bookingId);
        }

        public void CreateBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            booking.CustomerName =
                ValidateCustomerName(booking.CustomerName);

            if (booking.TourId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(booking.TourId), "Invalid tour ID!");

            if (booking.SeatCount <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(booking.SeatCount),
                    "Seat count must be greater than zero!");

            var tour = _tourRepository.GetById(booking.TourId);

            if (tour == null)
                throw new KeyNotFoundException("Tour not found!");

            if (tour.StartDate.Date < DateTime.Today)
                throw new InvalidOperationException(
                    "Cannot book a past tour!");

            int availableSeats =
                _tourRepository.GetAvailableSeats(tour.Id);

            if (availableSeats <= 0)
                throw new InvalidOperationException(
                    "There are no available seats for this tour!");

            if (booking.SeatCount > availableSeats)
                throw new InvalidOperationException(
                    $"Only {availableSeats} seats are available!");

            booking.Status = BookingStatus.Active;
            booking.IsDeleted = false;
            booking.PriceAtBooking = tour.Price;

            _bookingRepository.Add(booking);
        }

        public void DeleteBooking(int id)
        {
            var booking = GetBookingById(id);

            _bookingRepository.Delete(booking);
        }

        public List<Booking> FilterBookings(
    BookingStatus? bookingStatus,
    DateTime? startDate,
    DateTime? endDate,
    bool? sortAscending)
        {
            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be later than end date!");
            }

            if (bookingStatus.HasValue &&
                !Enum.IsDefined(typeof(BookingStatus), bookingStatus.Value))
            {
                throw new ArgumentException(
                    "Invalid booking status!");
            }

            return _bookingRepository.FilterBookings(
                bookingStatus,
                startDate,
                endDate,
                sortAscending);
        }

        //public List<Booking> GetAllBookings()
        //{
        //    return _bookingRepository.GetAll();
        //}

        public List<Booking> GetAllBookings()
        {
            return _bookingRepository.FilterBookings(
                null, null, null, null);
        }

        public Booking GetBookingById(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Invalid booking ID!");
            }
            var booking= _bookingRepository.GetById(id);
            if(booking == null)
            {
                throw new Exception("Booking not found!");
            }
            return booking;
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            if (tourId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(tourId), "Invalid tour ID!");

            var tour = _tourRepository.GetById(tourId);

            if (tour == null)
                throw new KeyNotFoundException("Tour not found!");

            return _bookingRepository.GetBookingsByTour(tourId);
        }

        public List<Booking> SearchBookings(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException(
                    "Customer name cannot be empty!");

            return _bookingRepository.SearchBookings(
                customerName.Trim());
        }

        public void UpdateBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            if (booking.Id <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(booking.Id), "Invalid booking ID!");

            string customerName =
                ValidateCustomerName(booking.CustomerName);

            if (booking.SeatCount <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(booking.SeatCount),
                    "Seat count must be greater than zero!");

            var existingBooking =
                _bookingRepository.GetById(booking.Id);

            if (existingBooking == null)
                throw new KeyNotFoundException("Booking not found!");

            if (existingBooking.Status == BookingStatus.Cancelled)
                throw new InvalidOperationException(
                    "Cancelled booking cannot be updated!");

            var tour = _tourRepository.GetById(existingBooking.TourId);

            if (tour == null)
                throw new KeyNotFoundException("Tour not found!");

            if (tour.StartDate.Date < DateTime.Today)
                throw new InvalidOperationException(
                    "Cannot update a booking for a past tour!");

            int availableSeats =
                _tourRepository.GetAvailableSeats(existingBooking.TourId);

            int availableSeatsForUpdate =
                availableSeats + existingBooking.SeatCount;

            if (booking.SeatCount > availableSeatsForUpdate)
                throw new InvalidOperationException(
                    $"Maximum allowed seat count is {availableSeatsForUpdate}!");

            existingBooking.CustomerName = customerName;
            existingBooking.SeatCount = booking.SeatCount;

            _bookingRepository.Update(existingBooking);
        }




        private string ValidateCustomerName(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException(
                    "Customer name cannot be empty!");

            string[] parts = customerName.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            customerName = string.Join(" ", parts);

            if (customerName.Length > 100)
                throw new ArgumentException(
                    "Customer name cannot exceed 100 characters!");

            foreach (string part in parts)
            {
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
                        throw new ArgumentException(
                            "Invalid characters in customer name!");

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
    }
}
