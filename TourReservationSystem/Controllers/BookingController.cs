using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public void CreateBooking(Booking booking)
        {
            _bookingService.CreateBooking(booking);
        }

        public void UpdateBooking(Booking booking)
        {
            _bookingService.UpdateBooking(booking);
        }

        public void DeleteBooking(int id)
        {
            _bookingService.DeleteBooking(id);
        }

        public void CancelBooking(int bookingId)
        {
            _bookingService.CancelBooking(bookingId);
        }

        public Booking GetBookingById(int id)
        {
            return _bookingService.GetBookingById(id);
        }

        public List<Booking> GetAllBookings()
        {
            return _bookingService.GetAllBookings();
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            return _bookingService.GetBookingsByTour(tourId);
        }

        public List<Booking> SearchBookings(string customerName)
        {
            return _bookingService.SearchBookings(customerName);
        }

        public List<Booking> FilterBookings(BookingStatus? bookingStatus, DateTime? startDate, DateTime? endDate, bool? sortAscending)
        {
            return _bookingService.FilterBookings( bookingStatus, startDate, endDate, sortAscending);
        }
    }
}
