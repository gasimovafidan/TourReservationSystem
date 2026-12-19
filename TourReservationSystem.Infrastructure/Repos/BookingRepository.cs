using Microsoft.EntityFrameworkCore;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Infrastructure.Data;

namespace TourReservationSystem.Infrastructure.Repos
{
    public class BookingRepository
        : BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context)
            : base(context)
        {
        }


        public override Booking? GetById(int id)
        {
            return _dbSet
                .Include(b => b.Tour)
                .Include(b => b.PriceDetails)
                .FirstOrDefault(b => b.Id == id && !b.IsDeleted);
        }

        public void CancelBooking(int bookingId)
        {
            var booking = GetById(bookingId);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");

            if (booking.Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Booking is already cancelled.");

            booking.Status = BookingStatus.Cancelled;

            _context.SaveChanges();
        }

        public List<Booking> FilterBookings(
            BookingStatus? bookingStatus,
            DateTime? startDate,
            DateTime? endDate,
            bool? sortAscending)
        {
            IQueryable<Booking> query = _dbSet
                .AsNoTracking()
                .Include(b => b.Tour)
                .Include(b => b.PriceDetails)
                .Where(b => !b.IsDeleted);

            if (bookingStatus.HasValue)
            {
                query = query.Where(b =>
                    b.Status == bookingStatus.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(b =>
                    b.CreatedAt >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(b =>
                    b.CreatedAt.Date <= endDate.Value.Date);
            }

            if (sortAscending == true)
            {
                query = query.OrderBy(b => b.SeatCount)
                             .ThenBy(b => b.Id);
            }
            else if (sortAscending == false)
            {
                query = query.OrderByDescending(b => b.SeatCount)
                             .ThenBy(b => b.Id);
            }

            return query.ToList();
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            return _dbSet
                .AsNoTracking()
                .Include(b => b.Tour)
                .Include(b => b.PriceDetails)
                .Where(b => !b.IsDeleted && b.TourId == tourId)
                .ToList();
        }

        public List<Booking> SearchBookings(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name cannot be empty.",
                    nameof(customerName));

            customerName = customerName.Trim();

            return _dbSet
                .AsNoTracking()
                .Include(b => b.Tour)
                .Include(b => b.PriceDetails)
                .Where(b => !b.IsDeleted &&
                    b.CustomerName.Contains(customerName))
                .ToList();
        }
    }
}