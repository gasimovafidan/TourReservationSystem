using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;
using TourReservationSystem.Infrastructure.Data;

namespace TourReservationSystem.Infrastructure.Repos
{
    public class TourRepository : BaseRepository<Tour>, ITourRepository
    {
        public TourRepository(AppDbContext context) : base(context)
        {
        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startDate, DateTime? endDate, bool? sortAscending)
        {
            IQueryable<Tour> query = _dbSet.Where(t => !t.IsDeleted);

            if (!string.IsNullOrWhiteSpace(destination))
            {
                destination = destination.Trim();
                query = query.Where(t => t.Destination.Contains(destination));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(t => t.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(t => t.Price <= maxPrice.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(t =>
                    t.StartDate >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(t =>
                    t.StartDate.Date <= endDate.Value.Date);
            }

            if (sortAscending == true)
            {
                query = query.OrderBy(t => t.Price)
                             .ThenBy(t => t.Id);
            }
            else if (sortAscending == false)
            {
                query = query.OrderByDescending(t => t.Price)
                             .ThenBy(t => t.Id);
            }

            return query.ToList();
        }

        public int GetAvailableSeats(int tourId)
        {
            var availableSeats = _dbSet
                .Where(t => t.Id == tourId && !t.IsDeleted)
                .Select(t => (int?)(t.Capacity - t.Bookings
                    .Where(b => b.Status == BookingStatus.Active
                             && !b.IsDeleted)
                    .Sum(b => b.SeatCount)))
                .FirstOrDefault();

            if (availableSeats == null)
            {
                throw new KeyNotFoundException("Tour not found.");
            }

            return availableSeats.Value;
        }

        public List<Tour> GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(topCount),
                    "Top count must be greater than zero.");
            }

            return _dbSet
                .AsNoTracking()
                .Where(t => !t.IsDeleted &&
                    t.Bookings.Any(b =>
                        b.Status == BookingStatus.Active &&
                        !b.IsDeleted))
                .OrderByDescending(t => t.Bookings
                    .Where(b => b.Status == BookingStatus.Active
                             && !b.IsDeleted)
                    .Sum(b => b.SeatCount))
                .ThenBy(t => t.Id)
                .Take(topCount)
                .ToList();
        }


        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                throw new ArgumentException(
                    "Keyword cannot be empty.",
                    nameof(keyword));
            }

            keyword = keyword.Trim();

            return _dbSet
                .AsNoTracking()
                .Where(t => !t.IsDeleted &&
                    (t.Name.Contains(keyword) ||
                     t.Destination.Contains(keyword)))
                .ToList();
        }

        public bool TourExists(string name, DateTime startDate)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Tour name cannot be empty.",
                    nameof(name));
            }

            name = name.Trim();

            return _dbSet.Any(t =>
                !t.IsDeleted &&
                t.Name == name &&
                t.StartDate.Date == startDate.Date);
        }

        public bool TourExists(
            string name,
            DateTime startDate,
            int excludedTourId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Tour name cannot be empty.",
                    nameof(name));
            }

            name = name.Trim();

            return _dbSet.Any(t =>
                !t.IsDeleted &&
                t.Id != excludedTourId &&
                t.Name == name &&
                t.StartDate.Date == startDate.Date);
        }




        public void DeleteWithBookings(Tour tour)
        {
            ArgumentNullException.ThrowIfNull(tour);

            var activeBookings = _context.Bookings
                .Where(b => b.TourId == tour.Id &&
                            !b.IsDeleted &&
                            b.Status == BookingStatus.Active)
                .ToList();

            foreach (var booking in activeBookings)
            {
                booking.Status = BookingStatus.Cancelled;
            }

            tour.IsDeleted = true;

            _context.SaveChanges();
        }
    }
}
