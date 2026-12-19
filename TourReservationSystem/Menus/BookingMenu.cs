using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.ConsoleApp.Helpers;
using TourReservationSystem.Controllers;
using TourReservationSystem.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class BookingMenu
    {
        private readonly BookingController _bookingController;
        public BookingMenu(BookingController bookingController)
        {
            _bookingController = bookingController;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.Header("BOOKING MANAGEMENT");

                ConsoleHelper.MenuItem("1", "Create Booking");
                ConsoleHelper.MenuItem("2", "Update Booking");
                ConsoleHelper.MenuItem("3", "Delete Booking");
                ConsoleHelper.MenuItem("4", "Cancel Booking");

                ConsoleHelper.Line();

                ConsoleHelper.MenuItem("5", "Get All Bookings");
                ConsoleHelper.MenuItem("6", "Get Booking By ID");
                ConsoleHelper.MenuItem("7", "Get Bookings By Tour");

                ConsoleHelper.Line();

                ConsoleHelper.MenuItem("8", "Search Bookings");
                ConsoleHelper.MenuItem("9", "Filter Bookings");

                ConsoleHelper.Line();

                ConsoleHelper.BackItem("Back");

                BookingMenuOption choice =
                    InputHelper.ReadMenuOption<BookingMenuOption>();

                switch (choice)
                {
                    case BookingMenuOption.CreateBooking:
                        _bookingController.CreateBooking();
                        break;

                    case BookingMenuOption.UpdateBooking:
                        _bookingController.UpdateBooking();
                        break;

                    case BookingMenuOption.DeleteBooking:
                        _bookingController.DeleteBooking();
                        break;

                    case BookingMenuOption.CancelBooking:
                        _bookingController.CancelBooking();
                        break;

                    case BookingMenuOption.GetAllBookings:
                        _bookingController.GetAllBookings();
                        break;

                    case BookingMenuOption.GetBookingById:
                        _bookingController.GetBookingById();
                        break;

                    case BookingMenuOption.GetBookingsByTour:
                        _bookingController.GetBookingsByTour();
                        break;

                    case BookingMenuOption.SearchBookings:
                        _bookingController.SearchBookings();
                        break;

                    case BookingMenuOption.FilterBookings:
                        _bookingController.FilterBookings();
                        break;

                    case BookingMenuOption.Back:
                        return;
                }
            }
        }
    }
}
