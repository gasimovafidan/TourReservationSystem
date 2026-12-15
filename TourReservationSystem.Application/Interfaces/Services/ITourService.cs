using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Interfaces.Services
{
    public interface ITourService
    {
        void CreateTour(Tour tour);
        void UpdateTour(Tour tour);
        void DeleteTour(int id, bool confirmWithBookings);

        Tour GetTourById(int id);
        List<Tour> GetAllTours();


        List<Tour> SearchTours(string keyword);

        List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startDate, DateTime? endDate, bool? sortAscending);

        int GetAvailableSeats(int tourId);

        List<Tour> GetMostBookedTours(int topCount);
    }
}
