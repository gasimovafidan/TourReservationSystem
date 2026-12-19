using TourReservationSystem.ConsoleApp.Helpers;
using TourReservationSystem.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class MainMenu
    {
        private readonly TourMenu _tourMenu;
        private readonly BookingMenu _bookingMenu;

        public MainMenu(
            TourMenu tourMenu,
            BookingMenu bookingMenu)
        {
            _tourMenu = tourMenu;
            _bookingMenu = bookingMenu;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.Header("MAIN MENU");

                ConsoleHelper.MenuItem("1", "Tour Management");
                ConsoleHelper.MenuItem("2", "Booking Management");

                ConsoleHelper.Line();

                ConsoleHelper.BackItem("Logout");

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
                        ConsoleHelper.Success("Logged out successfully!");
                        return;
                }
            }
        }
    }
}