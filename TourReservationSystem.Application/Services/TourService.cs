using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Application.Services
{
    public class TourService:ITourService
    {
        private readonly ITourRepository _tourRepository;
        private readonly IBookingRepository _bookingRepository;

        public TourService(ITourRepository tourRepository, IBookingRepository bookingRepository)
        {
            _tourRepository = tourRepository;
            _bookingRepository = bookingRepository;
        }

        public void CreateTour(Tour tour)
        {
            ArgumentNullException.ThrowIfNull(tour);

            if(string.IsNullOrWhiteSpace(tour.Name))
            {
                throw new Exception("Tour name cannot be empty!");
            }

            if (string.IsNullOrWhiteSpace(tour.Destination))
            {
                throw new Exception("Tour destination cannot be empty!");
            }

            if(tour.StartDate.Date< DateTime.Today)
            {
                throw new Exception("Tour date cannot be in the past!");
            }

            if (tour.Price <= 0)
            {
                throw new Exception("Tour price must be greater than zero!");
            }

            if(tour.Capacity <= 0)
            {
                throw new Exception("Capacity must be greater than zero!");
            }
            tour.Name=tour.Name.Trim();

            tour.Destination=tour.Destination.Trim();

            if(_tourRepository.TourExists(tour.Name, tour.StartDate))
            {
                throw new Exception("A tour with this name already exists on this day!");
            }

            _tourRepository.Add(tour);
        }

        public void DeleteTour(int id, bool confirmWithBookings)
        {
            if (id <= 0)
            {
                throw new Exception("Invalid tour ID!");
            }

            var tour = _tourRepository.GetById(id);

            if(tour == null)
            {
                throw new Exception("Tour not found!");
            }

            var bookings= _bookingRepository.GetBookingsByTour(id);
            if(bookings.Count>0 && !confirmWithBookings)
            {
                throw new Exception("Tour has bookings. Deletion was cancelled!");
            }
            _tourRepository.Delete(tour);
        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startDate, DateTime? endDate, bool? sortAscending)
        {
            if(minPrice.HasValue && minPrice.Value < 0)
            {
                throw new Exception("Minimum price cannot be negative!");
            }
            if(maxPrice.HasValue && maxPrice.Value < 0)
            {
                throw new Exception("Maximum price cannot be negative!");
            }
            if(minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
            {
                throw new Exception("Minimum price cannot be greater than maximum price!");
            }
            if (startDate.HasValue && endDate.HasValue && startDate.Value.Date > endDate.Value.Date)
            {
                throw new Exception("Start date cannot be later than end date!");
            }

            destination = string.IsNullOrWhiteSpace(destination) ? null : destination.Trim();

            return _tourRepository.FilterTours(destination, minPrice, maxPrice, startDate, endDate, sortAscending);
        }

        public List<Tour> GetAllTours()
        {
            return _tourRepository.GetAll();
        }

        public int GetAvailableSeats(int tourId)
        {
            if (tourId <= 0)
                throw new Exception("Invalid tour ID.");

            var tour = _tourRepository.GetById(tourId);

            if (tour == null)
                throw new Exception("Tour not found.");

            return _tourRepository.GetAvailableSeats(tourId);
        }

        public List<Tour> GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
                throw new Exception("Top count must be greater than zero.");

            return _tourRepository.GetMostBookedTours(topCount);
        }

        public Tour GetTourById(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid tour ID.");

            var tour = _tourRepository.GetById(id);

            if (tour == null)
                throw new Exception("Tour not found.");

            return tour;
        }

        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                throw new Exception("Search keyword cannot be empty!");
            }
            keyword = keyword.Trim();
            return _tourRepository.SearchTours(keyword);
        }

        public void UpdateTour(Tour tour)
        {
            ArgumentNullException.ThrowIfNull(tour);

            if (tour.Id <= 0)
            {
                throw new Exception("Invalid tour ID");
            }
            var existingTour= _tourRepository.GetById(tour.Id);
            if(existingTour ==null)
            {
                throw new Exception("Tour not found");
            }

            if (string.IsNullOrWhiteSpace(tour.Name))
            {
                throw new Exception("Tour name cannot be empty!");
            }

            if (string.IsNullOrWhiteSpace(tour.Destination))
            {
                throw new Exception("Tour destination cannot be empty!");
            }

            if (tour.StartDate.Date < DateTime.Today)
            {
                throw new Exception("Tour date cannot be in the past!");
            }

            if (tour.Price <= 0)
            {
                throw new Exception("Tour price must be greater than zero!");
            }

            if (tour.Capacity <= 0)
            {
                throw new Exception("Capacity must be greater than zero!");
            }

            tour.Name= tour.Name.Trim();
            tour.Destination= tour.Destination.Trim();

            if(_tourRepository.TourExists(tour.Name, tour.StartDate, tour.Id))
            {
                throw new Exception("A tour with this name already exists on this date.");
            }

            var activeSeats = _bookingRepository.GetBookingsByTour(tour.Id).Where(b => b.Status == BookingStatus.Active).Sum(b => b.SeatCount);

            if (tour.Capacity < activeSeats)
            {
                throw new Exception("Capacity cannot be less than already booked seats!");
            }

            existingTour.Name = tour.Name;
            existingTour.Destination = tour.Destination;
            existingTour.StartDate = tour.StartDate;
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;

            _tourRepository.Update(existingTour);
        }
    }
}
