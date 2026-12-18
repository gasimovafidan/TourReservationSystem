using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Domain.Entities;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;
        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void CreateTour()
        {
            try
            {
                Console.WriteLine("===CREATE TOUR===");
                Tour tour = new Tour
                {
                    Name = InputHelper.ReadString("Tour name:"),
                    Destination = InputHelper.ReadString("Destination: "),

                    StartDate = InputHelper.ReadDate("Start date (dd.MM.yyyy): "),

                    Price = InputHelper.ReadPositiveDecimal("Price: "),

                    Capacity = InputHelper.ReadPositiveInt("Capacity: ")
                };
                _tourService.CreateTour(tour);
                Console.WriteLine("Tour created successfully!");
            }
            catch(OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void UpdateTour()
        {
            try
            {
                Console.WriteLine("===UPDATE TOUR===");

                int id = InputHelper.ReadPositiveInt("Enter tour ID:");

                var existingTour = _tourService.GetTourById(id);

                Console.WriteLine($"Current name: {existingTour.Name}");
                Console.WriteLine($"Current price: {existingTour.Price:F2}");
                Console.WriteLine($"Current capacity: {existingTour.Capacity}");

                Tour updatedTour = new Tour
                {
                    Id = id,
                    Name = InputHelper.ReadString("New tour name:"),
                    Destination = InputHelper.ReadString("New destination: "),

                    StartDate = InputHelper.ReadDate("New date (dd.MM.yyyy): "),

                    Price = InputHelper.ReadPositiveDecimal("New price: "),

                    Capacity = InputHelper.ReadPositiveInt("New capacity: ")
                };

                _tourService.UpdateTour(updatedTour);
                Console.WriteLine("Tour updated successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("Update failed.");
            }
        }

        public void DeleteTour(int id, bool confirmWithBookings)
        {
            _tourService.DeleteTour(id, confirmWithBookings);
        }

        public Tour GetTourById(int id)
        {
           return _tourService.GetTourById(id);
        }

        public void GetAllTours()
        {
            try
            {
                var tours = _tourService.GetAllTours();
                DisplayTours(tours);
            }
            catch(Exception)
            {
                Console.WriteLine("Tours could not be loaded.");
            }
        }

        public void SearchTours()
        {
            try
            {
                string keyword = InputHelper.ReadString("Enter tour name or destination: ");
                var tours = _tourService.SearchTours(keyword);
                DisplayTours(tours);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
            }
            catch (Exception)
            {
                Console.WriteLine("Search failed.");
            }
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




        private void DisplayTours(List<Tour> tours)
        {
            if (tours.Count == 0)
            {
                Console.WriteLine("No tours found!");
                return;
            }

            foreach (var tour in tours)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine($"ID: {tour.Id}");
                Console.WriteLine($"Name: {tour.Name}");
                Console.WriteLine($"Destination: {tour.Destination}");
                Console.WriteLine($"Date: {tour.StartDate:dd.MM.yyyy}");
                Console.WriteLine($"Price: {tour.Price:F2} AZN");
                Console.WriteLine($"Capacity: {tour.Capacity}");
            }

            Console.WriteLine("----------------------------");
        }
    }
}
