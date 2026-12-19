using System;
using System.Text;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Application.Services;
using TourReservationSystem.ConsoleApp.Helpers;
using TourReservationSystem.Controllers;
using TourReservationSystem.Infrastructure.Data;
using TourReservationSystem.Infrastructure.Repos;
using TourReservationSystem.Menus;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.Title = "Tour Reservation System";

try
{
    // Database Context
    using AppDbContext appDbContext = new AppDbContext();

    // Repositories
    ITourRepository tourRepository =
        new TourRepository(appDbContext);

    IBookingRepository bookingRepository =
        new BookingRepository(appDbContext);

    IUserRepository userRepository =
        new UserRepository(appDbContext);

    // Services
    ITourService tourService =
        new TourService(tourRepository, bookingRepository);

    IBookingService bookingService =
        new BookingService(tourRepository, bookingRepository);

    IUserService userService =
        new UserService(userRepository);

    // Controllers
    TourController tourController =
        new TourController(tourService);

    BookingController bookingController =
        new BookingController(
            bookingService,
            tourService,
            userService);

    UserController userController =
        new UserController(userService);

    // Menus
    TourMenu tourMenu = new TourMenu(tourController);

    BookingMenu bookingMenu = new BookingMenu(bookingController);

    MainMenu mainMenu = new MainMenu(tourMenu, bookingMenu);

    AuthMenu authMenu = new AuthMenu(userController, mainMenu);

    // Start Application
    ConsoleHelper.Success("Tour Reservation System Started!");

    authMenu.Show();
}
catch (OperationCanceledException)
{
    ConsoleHelper.Warning("Application closed.");
}
catch (Exception)
{
    ConsoleHelper.Error(
        "An unexpected error occurred. Please restart the application.");
}
finally
{
    Console.ResetColor();
}