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
            IQueryable<Tour> query = _dbSet;
            if (destination != null)
            {
                query= query.Where(q=> q.Destination.Contains(destination));
            }
            if(minPrice.HasValue)
            {
                query = query.Where(q => q.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(t => t.Price <= maxPrice.Value);
            }


            if (startDate.HasValue)
            {
                query = query.Where(t => t.StartDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(t => t.StartDate <= endDate.Value);
            }

            if (sortAscending == true)
            {
                query = query.OrderBy(t => t.Price);
            }
            else if (sortAscending == false)
            {
                query = query.OrderByDescending(t => t.Price);
            }

            return query.ToList();
        }

        public int GetAvailableSeats(int tourId)
        {
            var tour = _context.Tours.Find(tourId);

            if (tour == null)
                throw new Exception("Tour not found.");

            int reservedSeats = _context.Bookings
                .Where(b => b.TourId == tourId && b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            return tour.Capacity - reservedSeats;
        }

        public List<Tour> GetMostBookedTours(int topCount)
        {
        
            return _context.Tours.Include(t => t.Bookings)
             .OrderByDescending(t => t.Bookings
                    .Where(b => b.Status == BookingStatus.Active)
                    .Sum(b => b.SeatCount))
                .Take(topCount)
                .ToList();
        }
        

        public List<Tour> SearchTours(string keyword)
        {
            return _dbSet.Where(t=> t.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) || t.Destination.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
