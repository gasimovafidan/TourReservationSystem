using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Interfaces.Repositories
{
    public interface ITourRepository:IBaseRepository<Tour>
    {
        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startDate, DateTime? endDate,
           bool? sortAscending );
        List<Tour> GetMostBookedTours(int topCount);
        int GetAvailableSeats(int tourId);

        bool TourExists(string name, DateTime startDate);

        bool TourExists(string name, DateTime startDate, int excludedTourId);


        void DeleteWithBookings(Tour tour);
    }
}
