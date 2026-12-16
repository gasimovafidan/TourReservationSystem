using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;
        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void CreateTour(Tour tour)
        {
            _tourService.CreateTour(tour);
        }

        public void UpdateTour(Tour tour)
        {
            _tourService.UpdateTour(tour);
        }

        public void DeleteTour(int id, bool confirmWithBookings)
        {
            _tourService.DeleteTour(id, confirmWithBookings);
        }

        public Tour GetTourById(int id)
        {
           return _tourService.GetTourById(id);
        }

        public List<Tour> GetAllTours()
        {
            return _tourService.GetAllTours();
        }

        public List<Tour> SearchTours(string keyword)
        {
            return _tourService.SearchTours(keyword);
        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startDate, DateTime? endDate, bool? sortAscending)
        {
            return _tourService.FilterTours(destination, minPrice, maxPrice, startDate, endDate, sortAscending);
        }

        public int GetAvailableSeats(int tourId)
        {
            return _tourService.GetAvailableSeats(tourId);
        }

        public List<Tour> GetMostBookedTours(int topCount)
        {
            return _tourService.GetMostBookedTours(topCount);
        }
    }
}
