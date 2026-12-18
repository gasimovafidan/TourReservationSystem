using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class MainMenu
    {
        private readonly TourMenu _tourMenu;
        private readonly BookingMenu _bookingMenu;

        public MainMenu(TourMenu tourMenu, BookingMenu bookingMenu)
        {
            _tourMenu = tourMenu;
            _bookingMenu = bookingMenu;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("===== MAIN MENU =====");
                Console.WriteLine("1. Tour Management");
                Console.WriteLine("2. Booking Management");
                Console.WriteLine("0. Logout");

                MainMenuOption choice =
                    InputHelper.ReadMenuOption<MainMenuOption>();

                switch (choice)
                {
                    case MainMenuOption.TourManagement:
                        _tourMenu.Show();
                        break;

                    case MainMenuOption.BookingManagement:
                        _bookingMenu.Show();
                        break;

                    case MainMenuOption.Logout:
                        Console.WriteLine("Logged out successfully!");
                        return;
                }
            }
        }
    }
}
