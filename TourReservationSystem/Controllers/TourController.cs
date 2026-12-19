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
                Console.WriteLine("=== CREATE TOUR ===");

                Tour tour = new Tour
                {
                    Name = InputHelper.ReadTourName(
                        "Tour name: "),

                    Destination = InputHelper.ReadDestination(
                        "Destination: "),

                    StartDate = InputHelper.ReadTourDate(
                        "Start date (dd.MM.yyyy): "),

                    Price = InputHelper.ReadTourPrice(
                        "Price: "),

                    Capacity = InputHelper.ReadCapacity(
                        "Capacity: ")
                };

                _tourService.CreateTour(tour);

                Console.WriteLine("Tour created successfully!");
                Console.WriteLine($"Tour ID: {tour.Id}");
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
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void UpdateTour()
        {
            try
            {
                Console.WriteLine("=== UPDATE TOUR ===");

                var tours = _tourService.GetAllTours();

                if (tours.Count == 0)
                {
                    Console.WriteLine("No tours found!");
                    return;
                }

                DisplayTours(tours);

                var existingTour = ReadExistingTour();

                if (existingTour.StartDate.Date < DateTime.Today)
                {
                    Console.WriteLine("Past tours cannot be updated!");
                    return;
                }

                int availableSeats =
                    _tourService.GetAvailableSeats(existingTour.Id);

                int reservedSeats =
                    existingTour.Capacity - availableSeats;

                Console.WriteLine(
                    "\nPress Enter to keep the current value.");

                Console.WriteLine($"Reserved seats: {reservedSeats}");

                Tour updatedTour = new Tour
                {
                    Id = existingTour.Id,

                    Name = InputHelper.ReadUpdatedTourName(
                        existingTour.Name),

                    Destination = InputHelper.ReadUpdatedDestination(
                        existingTour.Destination),

                    StartDate = InputHelper.ReadUpdatedTourDate(
                        existingTour.StartDate),

                    Price = InputHelper.ReadUpdatedPrice(
                        existingTour.Price),

                    Capacity = InputHelper.ReadUpdatedCapacity(
                        existingTour.Capacity, reservedSeats)
                };

                if (existingTour.Name == updatedTour.Name &&
                    existingTour.Destination == updatedTour.Destination &&
                    existingTour.StartDate.Date == updatedTour.StartDate.Date &&
                    existingTour.Price == updatedTour.Price &&
                    existingTour.Capacity == updatedTour.Capacity)
                {
                    Console.WriteLine("No changes detected!");
                    return;
                }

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
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void DeleteTour()
        {
            try
            {
                Console.WriteLine("=== DELETE TOUR ===");

                var tours = _tourService.GetAllTours();

                if (tours.Count == 0)
                {
                    Console.WriteLine("No tours found!");
                    return;
                }

                DisplayTours(tours);

                var tour = ReadExistingTour();

                Console.WriteLine($"Selected tour: {tour.Name}");

                bool confirm = InputHelper.ReadConfirmation(
                    "Delete this tour and cancel any active bookings?");

                if (!confirm)
                {
                    Console.WriteLine("Deletion cancelled.");
                    return;
                }

                _tourService.DeleteTour(tour.Id, true);

                Console.WriteLine("Tour deleted successfully!");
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
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void GetTourById()
        {
            try
            {
                int id = InputHelper.ReadPositiveInt("Enter tour ID:");
                var tour = _tourService.GetTourById(id);
                DisplayTours(new List<Tour> { tour });
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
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
                Console.WriteLine("An unexpected error occurred.");
            }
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

        public void FilterTours()
        {
            try
            {
                Console.WriteLine("===FILTER TOURS===");
                Console.WriteLine("Press Enter to skip a filter");
                string? destination = InputHelper.ReadOptionalString("Destination:");
                decimal? minPrice = InputHelper.ReadOptionalDecimal("Minimum price:");

                decimal? maxPrice;
                while (true)
                {
                    maxPrice = InputHelper.ReadOptionalDecimal("Maximum price: ");

                    if (minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
                    {
                        Console.WriteLine("Maximum price cannot be less than minimum price!");
                        continue;
                    }
                    break;
                }

                DateTime? startDate = InputHelper.ReadOptionalDate("Start date (dd.MM.yyyy): ");

                DateTime? endDate;

                while (true)
                {
                    endDate = InputHelper.ReadOptionalDate("End date (dd.MM.yyyy): ");

                    if (startDate.HasValue && endDate.HasValue && startDate.Value.Date > endDate.Value.Date)
                    {
                        Console.WriteLine("End date cannot be earlier than start date!");
                        continue;
                    }
                    break;
                }

                Console.WriteLine("Sort by price:");

                bool? sortAscending = InputHelper.ReadSortOrder();

                var tours = _tourService.FilterTours(destination, minPrice, maxPrice, startDate, endDate, sortAscending);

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
                Console.WriteLine("An unexpected error occurred.");
            }
        }
            
        

        public void GetAvailableSeats()
        {
            try
            {
                var tour = ReadExistingTour();

                int availableSeats = _tourService.GetAvailableSeats(tour.Id);
                if (availableSeats == 0)
                {
                    Console.WriteLine("This tour is fully booked!");
                    return;
                }

                if (availableSeats < 0)
                {
                    Console.WriteLine("Tour capacity data is inconsistent.");
                    return;
                }

                Console.WriteLine($"Available seats: {availableSeats}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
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
                Console.WriteLine("An unexpected error occurred.");
            }
        }

        public void GetMostBookedTours()
        {
            try
            {
                int topCount = InputHelper.ReadPositiveInt("How many top tours do you want to see? ");
                var tours = _tourService.GetMostBookedTours(topCount);

                if (tours.Count == 0)
                {
                    Console.WriteLine("No tours with active bookings found!");
                    return;
                }
                Console.WriteLine("===MOST BOOKED TOURS===");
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
                Console.WriteLine("An unexpected error occurred.");
            }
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
                int availableSeats =
                    _tourService.GetAvailableSeats(tour.Id);

                int reservedSeats =
                    tour.Capacity - availableSeats;

                Console.WriteLine("--------------------------------");

                Console.WriteLine($"ID: {tour.Id}");
                Console.WriteLine($"Name: {tour.Name}");
                Console.WriteLine($"Destination: {tour.Destination}");

                Console.WriteLine(
                    $"Date: {tour.StartDate:dd.MM.yyyy}");

                Console.WriteLine($"Price: {tour.Price:F2} AZN");

                Console.WriteLine($"Total capacity: {tour.Capacity}");

                Console.WriteLine($"Reserved seats: {reservedSeats}");

                Console.WriteLine($"Available seats: {availableSeats}");

                if (availableSeats == 0)
                {
                    Console.WriteLine("Status: Fully booked");
                }
                else if (availableSeats > 0)
                {
                    Console.WriteLine("Status: Available");
                }
                else
                {
                    Console.WriteLine("Status: Overbooked");
                }

                Console.WriteLine("--------------------------------");
            }
        }


        private Tour ReadExistingTour()
        {
            while (true)
            {
                try
                {
                    string input = InputHelper.ReadString(
                        "Enter tour ID (0 to cancel): ");

                    if (input == "0")
                        throw new OperationCanceledException();

                    if (!int.TryParse(input, out int id) || id <= 0)
                    {
                        Console.WriteLine("Invalid tour ID!");
                        continue;
                    }

                    return _tourService.GetTourById(id);
                }
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
