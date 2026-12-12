using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Application.Interfaces.Repositories
{
    public interface IBookingRepository:IBaseRepository<Booking>
    {
        List<Booking> GetBookingsByTour(int tourId);
        List<Booking> SearchBookings(string customerName);
        List<Booking> FilterBookings(BookingStatus? bookingStatus,DateTime? startDate,DateTime? endDate, bool? sortAscending);
        void CancelBooking(int bookingId);
    }
}
