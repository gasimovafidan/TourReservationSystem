using System;
using System.Collections.Generic;
using System.Text;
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
            Console.WriteLine("================================");
            Console.WriteLine("        TOUR MANAGEMENT");
            Console.WriteLine("================================");
            Console.WriteLine("1. Create Tour");
            Console.WriteLine("2. Update Tour");
            Console.WriteLine("3. Delete Tour");
            Console.WriteLine("4. Get All Tours");
            Console.WriteLine("5. Get Tour By ID");
            Console.WriteLine("6. Search Tours");
            Console.WriteLine("7. Filter Tours");
            Console.WriteLine("8. Get Available Seats");
            Console.WriteLine("9. Get Most Booked Tours");
            Console.WriteLine("0. Back");

            TourMenuOption choice =InputHelper.ReadMenuOption<TourMenuOption>();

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
