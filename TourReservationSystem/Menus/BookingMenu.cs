using System;
using System.Collections.Generic;
using System.Text;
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
                Console.WriteLine("===== BOOKING MANAGEMENT =====");
                Console.WriteLine("1. Create Booking");
                Console.WriteLine("2. Update Booking");
                Console.WriteLine("3. Delete Booking");
                Console.WriteLine("4. Cancel Booking");
                Console.WriteLine("5. Get All Bookings");
                Console.WriteLine("6. Get Booking By ID");
                Console.WriteLine("7. Get Bookings By Tour");
                Console.WriteLine("8. Search Bookings");
                Console.WriteLine("9. Filter Bookings");
                Console.WriteLine("0. Back");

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
