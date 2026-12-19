using TourReservationSystem.ConsoleApp.Helpers;
using TourReservationSystem.Controllers;
using TourReservationSystem.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class TourMenu
    {
        private readonly TourController _tourController;

        public TourMenu(TourController tourController)
        {
            _tourController = tourController;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.Header("TOUR MANAGEMENT");

                ConsoleHelper.MenuItem("1", "Create Tour");
                ConsoleHelper.MenuItem("2", "Update Tour");
                ConsoleHelper.MenuItem("3", "Delete Tour");

                ConsoleHelper.Line();

                ConsoleHelper.MenuItem("4", "Get All Tours");
                ConsoleHelper.MenuItem("5", "Get Tour By ID");
                ConsoleHelper.MenuItem("6", "Search Tours");
                ConsoleHelper.MenuItem("7", "Filter Tours");

                ConsoleHelper.Line();

                ConsoleHelper.MenuItem("8", "Get Available Seats");
                ConsoleHelper.MenuItem("9", "Get Most Booked Tours");

                ConsoleHelper.Line();

                ConsoleHelper.BackItem("Back");

                TourMenuOption choice =
                    InputHelper.ReadMenuOption<TourMenuOption>();

                switch (choice)
                {
                    case TourMenuOption.CreateTour:
                        _tourController.CreateTour();
                        break;

                    case TourMenuOption.UpdateTour:
                        _tourController.UpdateTour();
                        break;

                    case TourMenuOption.DeleteTour:
                        _tourController.DeleteTour();
                        break;

                    case TourMenuOption.GetAllTours:
                        _tourController.GetAllTours();
                        break;

                    case TourMenuOption.GetTourById:
                        _tourController.GetTourById();
                        break;

                    case TourMenuOption.SearchTours:
                        _tourController.SearchTours();
                        break;

                    case TourMenuOption.FilterTours:
                        _tourController.FilterTours();
                        break;

                    case TourMenuOption.GetAvailableSeats:
                        _tourController.GetAvailableSeats();
                        break;

                    case TourMenuOption.GetMostBookedTours:
                        _tourController.GetMostBookedTours();
                        break;

                    case TourMenuOption.Back:
                        return;
                }
            }
        }
    }
}