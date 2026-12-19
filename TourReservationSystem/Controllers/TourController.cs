using System;
using System.Collections.Generic;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.ConsoleApp.Helpers;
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
                ConsoleHelper.Header("CREATE TOUR");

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

                ConsoleHelper.Line();

                ConsoleHelper.Success(
                    "Tour created successfully!");

                ConsoleHelper.DisplayField(
                    "Tour ID:",
                    tour.Id.ToString(),
                    ConsoleColor.Magenta);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void UpdateTour()
        {
            try
            {
                ConsoleHelper.Header("UPDATE TOUR");

                var tours = _tourService.GetAllTours();

                if (tours.Count == 0)
                {
                    ConsoleHelper.Warning("No tours found!");
                    return;
                }

                DisplayTours(tours);

                var existingTour = ReadExistingTour();

                if (existingTour.StartDate.Date < DateTime.Today)
                {
                    ConsoleHelper.Warning(
                        "Past tours cannot be updated!");

                    return;
                }

                int availableSeats =
                    _tourService.GetAvailableSeats(existingTour.Id);

                int reservedSeats =
                    existingTour.Capacity - availableSeats;

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Selected tour:",
                    existingTour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Reserved seats:",
                    reservedSeats.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.Line();

                ConsoleHelper.Info(
                    "Press Enter to keep the current value.");

                Console.WriteLine();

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
                    ConsoleHelper.Warning(
                        "No changes detected!");

                    return;
                }

                _tourService.UpdateTour(updatedTour);

                ConsoleHelper.Line();

                ConsoleHelper.Success(
                    "Tour updated successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void DeleteTour()
        {
            try
            {
                ConsoleHelper.Header("DELETE TOUR");

                var tours = _tourService.GetAllTours();

                if (tours.Count == 0)
                {
                    ConsoleHelper.Warning("No tours found!");
                    return;
                }

                DisplayTours(tours);

                var tour = ReadExistingTour();

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Selected tour:",
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Tour ID:",
                    tour.Id.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.Line();

                ConsoleHelper.Warning(
                    "All active bookings for this tour will be cancelled!");

                bool confirm = InputHelper.ReadConfirmation(
                    "Are you sure you want to delete this tour?");

                if (!confirm)
                {
                    ConsoleHelper.Warning("Deletion cancelled.");
                    return;
                }

                _tourService.DeleteTour(tour.Id, true);

                ConsoleHelper.Line();

                ConsoleHelper.Success(
                    "Tour deleted successfully!");
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void GetTourById()
        {
            try
            {
                ConsoleHelper.Header("TOUR DETAILS");

                var tour = ReadExistingTour();

                DisplayTours(new List<Tour> { tour });
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void GetAllTours()
        {
            try
            {
                ConsoleHelper.Header("ALL TOURS");

                var tours = _tourService.GetAllTours();

                DisplayTours(tours);
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "Tours could not be loaded.");
            }
        }

        public void SearchTours()
        {
            try
            {
                ConsoleHelper.Header("SEARCH TOURS");

                string keyword = InputHelper.ReadString(
                    "Enter tour name or destination: ");

                var tours = _tourService.SearchTours(keyword);

                DisplayTours(tours);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error("Search failed.");
            }
        }

        public void FilterTours()
        {
            try
            {
                ConsoleHelper.Header("FILTER TOURS");

                ConsoleHelper.Info(
                    "Press Enter to skip a filter.");

                Console.WriteLine();

                string? destination =
                    InputHelper.ReadOptionalString(
                        "Destination: ");

                decimal? minPrice =
                    InputHelper.ReadOptionalDecimal(
                        "Minimum price: ");

                decimal? maxPrice;

                while (true)
                {
                    maxPrice = InputHelper.ReadOptionalDecimal(
                        "Maximum price: ");

                    if (minPrice.HasValue &&
                        maxPrice.HasValue &&
                        minPrice.Value > maxPrice.Value)
                    {
                        ConsoleHelper.Error(
                            "Maximum price cannot be less than minimum price!");

                        continue;
                    }

                    break;
                }

                DateTime? startDate =
                    InputHelper.ReadOptionalDate(
                        "From date (dd.MM.yyyy): ");

                DateTime? endDate;

                while (true)
                {
                    endDate = InputHelper.ReadOptionalDate(
                        "To date (dd.MM.yyyy): ");

                    if (startDate.HasValue &&
                        endDate.HasValue &&
                        startDate.Value.Date > endDate.Value.Date)
                    {
                        ConsoleHelper.Error(
                            "End date cannot be earlier than start date!");

                        continue;
                    }

                    break;
                }

                ConsoleHelper.Line();

                ConsoleHelper.Info("Sort by price:");

                bool? sortAscending =
                    InputHelper.ReadSortOrder();

                var tours = _tourService.FilterTours(
                    destination,
                    minPrice,
                    maxPrice,
                    startDate,
                    endDate,
                    sortAscending);

                DisplayTours(tours);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void GetAvailableSeats()
        {
            try
            {
                ConsoleHelper.Header("AVAILABLE SEATS");

                var tour = ReadExistingTour();

                int availableSeats =
                    _tourService.GetAvailableSeats(tour.Id);

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Tour:",
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.DisplayField(
                    "Total capacity:",
                    tour.Capacity.ToString());

                ConsoleHelper.DisplayField(
                    "Reserved seats:",
                    (tour.Capacity - availableSeats).ToString(),
                    ConsoleColor.Magenta);

                if (availableSeats == 0)
                {
                    ConsoleHelper.DisplayField(
                        "Available seats:",
                        "0",
                        ConsoleColor.Red);

                    ConsoleHelper.Warning(
                        "This tour is fully booked!");

                    return;
                }

                if (availableSeats < 0)
                {
                    ConsoleHelper.Error(
                        "Tour capacity data is inconsistent.");

                    return;
                }

                ConsoleHelper.DisplayField(
                    "Available seats:",
                    availableSeats.ToString(),
                    ConsoleColor.Green);

                ConsoleHelper.Line();
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        public void GetMostBookedTours()
        {
            try
            {
                ConsoleHelper.Header("MOST BOOKED TOURS");

                int topCount = InputHelper.ReadPositiveInt(
                    "How many top tours do you want to see? ");

                var tours =
                    _tourService.GetMostBookedTours(topCount);

                if (tours.Count == 0)
                {
                    ConsoleHelper.Warning(
                        "No tours with active bookings found!");

                    return;
                }

                DisplayTours(tours);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (OperationCanceledException)
            {
                ConsoleHelper.Warning("Operation cancelled.");
            }
            catch (Exception)
            {
                ConsoleHelper.Error(
                    "An unexpected error occurred.");
            }
        }

        private void DisplayTours(List<Tour> tours)
        {
            if (tours.Count == 0)
            {
                ConsoleHelper.Warning("No tours found!");
                return;
            }

            Console.WriteLine();

            ConsoleHelper.Info(
                $"Tours found: {tours.Count}");

            foreach (var tour in tours)
            {
                int availableSeats =
                    _tourService.GetAvailableSeats(tour.Id);

                int reservedSeats =
                    tour.Capacity - availableSeats;

                Console.WriteLine();

                ConsoleHelper.Line();

                ConsoleHelper.WriteColor(
                    $"   #{tour.Id}  ",
                    ConsoleColor.Magenta);

                ConsoleHelper.WriteLineColor(
                    tour.Name,
                    ConsoleColor.Cyan);

                ConsoleHelper.Line();

                ConsoleHelper.DisplayField(
                    "Destination:",
                    tour.Destination);

                ConsoleHelper.DisplayField(
                    "Start date:",
                    tour.StartDate.ToString("dd.MM.yyyy"));

                ConsoleHelper.DisplayField(
                    "Price:",
                    $"{tour.Price:F2} AZN",
                    ConsoleColor.Yellow);

                ConsoleHelper.DisplayField(
                    "Total capacity:",
                    tour.Capacity.ToString());

                ConsoleHelper.DisplayField(
                    "Reserved seats:",
                    reservedSeats.ToString(),
                    ConsoleColor.Magenta);

                ConsoleHelper.DisplayField(
                    "Available seats:",
                    availableSeats.ToString(),
                    availableSeats > 0
                        ? ConsoleColor.Green
                        : ConsoleColor.Red);

                if (availableSeats == 0)
                {
                    ConsoleHelper.DisplayField(
                        "Status:",
                        "FULLY BOOKED",
                        ConsoleColor.Red);
                }
                else if (availableSeats > 0)
                {
                    ConsoleHelper.DisplayField(
                        "Status:",
                        "AVAILABLE",
                        ConsoleColor.Green);
                }
                else
                {
                    ConsoleHelper.DisplayField(
                        "Status:",
                        "OVERBOOKED",
                        ConsoleColor.Red);
                }

                ConsoleHelper.Line();
            }

            Console.WriteLine();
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
                        ConsoleHelper.Error("Invalid tour ID!");
                        continue;
                    }

                    return _tourService.GetTourById(id);
                }
                catch (KeyNotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }
    }
}