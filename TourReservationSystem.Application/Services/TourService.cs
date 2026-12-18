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
            ValidateTour(tour);

            if (_tourRepository.TourExists(tour.Name, tour.StartDate))
            {
                throw new InvalidOperationException("A tour with this name already exists on this day!");
            }

            _tourRepository.Add(tour);
        }

        public void DeleteTour(int id, bool confirmWithBookings)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(id), "Invalid tour ID!");

            var tour = _tourRepository.GetById(id);

            if (tour == null)
                throw new KeyNotFoundException("Tour not found!");

            bool hasActiveBookings = _bookingRepository
                .GetBookingsByTour(id)
                .Any(b => b.Status == BookingStatus.Active);

            if (hasActiveBookings && !confirmWithBookings)
            {
                throw new InvalidOperationException(
                    "Tour has active bookings. Deletion was cancelled!");
            }

            _tourRepository.DeleteWithBookings(tour);
        }

        public List<Tour> FilterTours(
    string? destination,
    decimal? minPrice,
    decimal? maxPrice,
    DateTime? startDate,
    DateTime? endDate,
    bool? sortAscending)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                destination = null;
            }
            else
            {
                destination = destination.Trim();

                if (destination.Length > 150)
                    throw new ArgumentException(
                        "Destination cannot exceed 150 characters!");
            }

            if (minPrice.HasValue && minPrice.Value < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(minPrice),
                    "Minimum price cannot be negative!");

            if (maxPrice.HasValue && maxPrice.Value < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(maxPrice),
                    "Maximum price cannot be negative!");

            if (minPrice.HasValue && maxPrice.HasValue &&
                minPrice.Value > maxPrice.Value)
            {
                throw new ArgumentException(
                    "Minimum price cannot exceed maximum price!");
            }

            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be later than end date!");
            }

            return _tourRepository.FilterTours(
                destination,
                minPrice,
                maxPrice,
                startDate,
                endDate,
                sortAscending);
        }

        public List<Tour> GetAllTours()
        {
            return _tourRepository.GetAll();
        }

        public int GetAvailableSeats(int tourId)
        {
            if (tourId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(tourId), "Invalid tour ID.");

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
                throw new ArgumentOutOfRangeException(
                    nameof(tour.Id), "Invalid tour ID!");

            var existingTour = _tourRepository.GetById(tour.Id);

            if (existingTour == null)
                throw new KeyNotFoundException("Tour not found!");

            if (existingTour.StartDate.Date < DateTime.Today)
                throw new InvalidOperationException("Past tours cannot be updated!");

            ValidateTour(tour);

            if (_tourRepository.TourExists(
                tour.Name, tour.StartDate, tour.Id))
            {
                throw new InvalidOperationException(
                    "A tour with this name already exists on this date!");
            }

            int activeSeats = _bookingRepository
    .GetBookingsByTour(tour.Id)
    .Where(b => b.Status == BookingStatus.Active)
    .Sum(b => b.SeatCount);

            if (tour.Capacity < activeSeats)
            {
                throw new InvalidOperationException(
                    "Capacity cannot be less than already booked seats!");
            }

            existingTour.Name = tour.Name;
            existingTour.Destination = tour.Destination;
            existingTour.StartDate = tour.StartDate;
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;

            _tourRepository.Update(existingTour);
        }





        private void ValidateTour(Tour tour)
        {
            ArgumentNullException.ThrowIfNull(tour);

            if (string.IsNullOrWhiteSpace(tour.Name))
                throw new ArgumentException(
                    "Tour name cannot be empty!");

            if (string.IsNullOrWhiteSpace(tour.Destination))
                throw new ArgumentException(
                    "Tour destination cannot be empty!");

            tour.Name = tour.Name.Trim();
            tour.Destination = tour.Destination.Trim();

            if (tour.Name.Length > 100)
                throw new ArgumentException(
                    "Tour name cannot exceed 100 characters!");

            if (tour.Destination.Length > 150)
                throw new ArgumentException(
                    "Destination cannot exceed 150 characters!");

            if (!tour.Name.Any(char.IsLetter))
                throw new ArgumentException(
                    "Tour name must contain at least one letter!");

            if (!tour.Destination.Any(char.IsLetter))
                throw new ArgumentException(
                    "Destination must contain at least one letter!");

            if (tour.StartDate.Date < DateTime.Today)
                throw new ArgumentException(
                    "Tour date cannot be in the past!");

            if (tour.Price <= 0)
                throw new ArgumentException(
                    "Tour price must be greater than zero!");

            if (tour.Price > 9999999999999999.99m)
                throw new ArgumentException(
                    "Tour price is too large!");

            if (tour.Price != decimal.Round(tour.Price, 2))
                throw new ArgumentException(
                    "Price can have at most 2 decimal places!");

            if (tour.Capacity <= 0)
                throw new ArgumentException(
                    "Capacity must be greater than zero!");
        }
    }
}
