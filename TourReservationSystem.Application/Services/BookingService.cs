using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Application.Helpers;
using TourReservationSystem.Application.Validators;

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
            BookingValidator.ValidateBookingId(bookingId);

            _bookingRepository.CancelBooking(bookingId);
        }

        public void CreateBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            booking.CustomerName =BookingValidator.ValidateCustomerName(booking.CustomerName);

            BookingValidator.ValidateTourId(booking.TourId);

            BookingValidator.ValidateSeatCount(booking.SeatCount);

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

            booking.PriceDetails = new List<BookingPriceDetail>
{
    new BookingPriceDetail
    {
        SeatCount = booking.SeatCount,
        UnitPrice = tour.Price
    }
};

            _bookingRepository.Add(booking);
        }

        public void DeleteBooking(int id)
        {
            BookingValidator.ValidateBookingId(id);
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
                throw new ArgumentOutOfRangeException(
                    nameof(id), "Invalid booking ID!");

            var booking = _bookingRepository.GetById(id);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found!");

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

            BookingValidator.ValidateBookingId(booking.Id);

            string customerName =
                BookingValidator.ValidateCustomerName(
                    booking.CustomerName);

            BookingValidator.ValidateSeatCount(booking.SeatCount);

            var existingBooking =
                _bookingRepository.GetById(booking.Id);

            if (existingBooking == null)
                throw new KeyNotFoundException(
                    "Booking not found!");

            if (existingBooking.Status == BookingStatus.Cancelled)
                throw new InvalidOperationException(
                    "Cancelled booking cannot be updated!");

            var tour = _tourRepository.GetById(
                existingBooking.TourId);

            if (tour == null)
                throw new KeyNotFoundException("Tour not found!");

            if (tour.StartDate.Date < DateTime.Today)
                throw new InvalidOperationException(
                    "Cannot update a booking for a past tour!");

            int availableSeats =
                _tourRepository.GetAvailableSeats(
                    existingBooking.TourId);

            int maxSeats =
                availableSeats + existingBooking.SeatCount;

            if (booking.SeatCount > maxSeats)
                throw new InvalidOperationException(
                    $"Maximum allowed seat count is {maxSeats}!");

            BookingPriceCalculator.CalculateTotalPrice(existingBooking);

            int difference =
                booking.SeatCount - existingBooking.SeatCount;

            if (difference > 0)
            {
                existingBooking.PriceDetails.Add(
                    new BookingPriceDetail
                    {
                        SeatCount = difference,
                        UnitPrice = tour.Price
                    });
            }
            else if (difference < 0)
            {
                int seatsToRemove = -difference;

                var details = existingBooking.PriceDetails
                    .Where(p => !p.IsDeleted)
                    .OrderByDescending(p => p.Id)
                    .ToList();

                foreach (var detail in details)
                {
                    if (seatsToRemove == 0)
                        break;

                    if (detail.SeatCount <= seatsToRemove)
                    {
                        seatsToRemove -= detail.SeatCount;

                        detail.IsDeleted = true;
                    }
                    else
                    {
                        detail.SeatCount -= seatsToRemove;

                        seatsToRemove = 0;
                    }
                }
            }

            existingBooking.CustomerName = customerName;
            existingBooking.SeatCount = booking.SeatCount;

            _bookingRepository.Update(existingBooking);
        }


    }
}
