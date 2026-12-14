using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Infrastructure.Data;

namespace TourReservationSystem.Infrastructure.Repos
{
    public class BookingRepository: BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context):base(context) { }

        public void CancelBooking(int bookingId)
        {
            var booking = _dbSet.FirstOrDefault(
                b => b.Id == bookingId && !b.IsDeleted);

            if (booking == null)
                throw new Exception("Booking not found.");

            if (booking.Status == BookingStatus.Cancelled)
                throw new Exception("Booking is already cancelled.");

            booking.Status = BookingStatus.Cancelled;

            _context.SaveChanges();
        }

        public List<Booking> FilterBookings(BookingStatus? bookingStatus, DateTime? startDate, DateTime? endDate, bool? sortAscending)
        {
            IQueryable<Booking> query = _dbSet.Where(b => !b.IsDeleted);
            if (bookingStatus.HasValue)
            {
                query = query.Where(b => b.Status == bookingStatus.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(b => b.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(b => b.CreatedAt <= endDate.Value);
            }

            if (sortAscending == true)
            {
                query = query.OrderBy(b => b.SeatCount);
            }
            else if (sortAscending == false)
            {
                query = query.OrderByDescending(b => b.SeatCount);
            }

            return query.ToList();
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            return _dbSet.Where(b=> !b.IsDeleted && b.TourId==tourId).ToList();
        }

        public List<Booking> SearchBookings(string customerName)
        {
            return _dbSet.Where(b=> !b.IsDeleted && b.CustomerName.ToLower().Contains(customerName.ToLower())).ToList();
        }
    }
}
