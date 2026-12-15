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
            {
                throw new Exception("Invalid booking ID!");
            }

            var booking = _bookingRepository.GetById(bookingId);

            if (booking == null)
            {
                throw new Exception("Booking not found!");
            }


            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new Exception("Booking is already cancelled!");
            }


            booking.Status = BookingStatus.Cancelled;

            _bookingRepository.Update(booking);
        }

        public void CreateBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            if (string.IsNullOrWhiteSpace(booking.CustomerName))
            {
                throw new Exception("Customer name cannot be empty!");
            }
            booking.CustomerName= booking.CustomerName.Trim();

            if (booking.TourId <= 0)
            {
                throw new Exception("Invalid Tour ID!");
            }

            var tour = _tourRepository.GetById(booking.TourId);

            if (tour == null)
            {
                throw new Exception("Tour not found!");
            }

            if (tour.StartDate.Date < DateTime.Today)
                throw new Exception("Cannot book a tour that has already passed!");

            if (booking.SeatCount <= 0)
            {
                throw new Exception("Seat count must be greater than zero!");
            }

            int availableSeats= _tourRepository.GetAvailableSeats(tour.Id);

            if (booking.SeatCount > availableSeats)
            {
                throw new Exception("Not enough available seats!");
            }

            booking.Status = BookingStatus.Active;
            booking.IsDeleted = false;
            booking.PriceAtBooking = tour.Price;
            _bookingRepository.Add(booking);
        }

        public void DeleteBooking(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Invalid booking ID!");
            }

            var booking = _bookingRepository.GetById(id);

            if (booking == null)
            {
                throw new Exception("Booking not found!");
            }

            _bookingRepository.Delete(booking);
        }

        public List<Booking> FilterBookings(BookingStatus? bookingStatus, DateTime? startDate, DateTime? endDate, bool? sortAscending)
        {
            if(startDate.HasValue && endDate.HasValue)
            {
                if(startDate.Value.Date > endDate.Value.Date)
                {
                    throw new Exception("Start date cannot be later than end date!");
                }
            }

            if (bookingStatus.HasValue)
            {
                if (bookingStatus != BookingStatus.Active && bookingStatus != BookingStatus.Cancelled)
                {
                    throw new Exception("Invalid booking status!");
                }
            }

            return _bookingRepository.FilterBookings(bookingStatus, startDate, endDate, sortAscending);
        }

        public List<Booking> GetAllBookings()
        {
            return _bookingRepository.GetAll();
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
            if(tourId <= 0)
            {
                throw new Exception("Invalid Tour ID");
            }
            return _bookingRepository.GetBookingsByTour(tourId);
        }

        public List<Booking> SearchBookings(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new Exception("Customer name cannot be empty!");
            }
            customerName = customerName.Trim();
            return _bookingRepository.SearchBookings(customerName);
        }

        public void UpdateBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            if (booking.Id <= 0)
            {
                throw new Exception("Invalid booking ID!");
            }

            var existingBooking= _bookingRepository.GetById(booking.Id);
            if (existingBooking == null)
            {
                throw new Exception("Booking not found!");
            }
            if(existingBooking.Status== BookingStatus.Cancelled)
            {
                throw new Exception("Cancelled booking cannot be updated!");
            }

            if (string.IsNullOrWhiteSpace(booking.CustomerName))
            {
                throw new Exception("Customer name cannot be empty!");
            }

            if (booking.SeatCount <= 0)
            {
                throw new Exception("Seat count must be greater than zero!");
            }

            booking.CustomerName = booking.CustomerName.Trim();

            int availableSeats = _tourRepository.GetAvailableSeats(existingBooking.TourId);

            int availableSeatsForUpdate = availableSeats + existingBooking.SeatCount;

            if (booking.SeatCount > availableSeatsForUpdate)
            {
                throw new Exception("Not enough available seats!");
            }

            existingBooking.CustomerName = booking.CustomerName;
            existingBooking.SeatCount = booking.SeatCount;

            _bookingRepository.Update(existingBooking);
        }
    }
}
