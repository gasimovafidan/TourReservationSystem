using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Application.Interfaces.Services
{
    public interface IBookingService
    {
        void CreateBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(int id);

        Booking GetBookingById(int id);
        List<Booking> GetAllBookings();

        List<Booking> GetBookingsByTour(int tourId);
        List<Booking> SearchBookings(string customerName);

        List<Booking> FilterBookings(BookingStatus? bookingStatus, DateTime? startDate, DateTime? endDate, bool? sortAscending);
        void CancelBooking(int bookingId);
    }
}
