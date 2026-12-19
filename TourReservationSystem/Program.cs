using Microsoft.Extensions.DependencyInjection;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Application.Services;
using TourReservationSystem.Controllers;
using TourReservationSystem.Infrastructure.Data;
using TourReservationSystem.Infrastructure.Repos;
using TourReservationSystem.Menus;

AppDbContext appDbContext = new AppDbContext();


ITourRepository tourRepository = new TourRepository(appDbContext);
IBookingRepository bookingRepository = new BookingRepository(appDbContext);
IUserRepository userRepository = new UserRepository(appDbContext);


ITourService tourService = new TourService(tourRepository, bookingRepository);
IBookingService bookingService = new BookingService(tourRepository, bookingRepository);
IUserService userService = new UserService(userRepository);


TourController tourController = new TourController(tourService);
BookingController bookingController = new BookingController(bookingService, tourService, userService);
UserController userController = new UserController(userService);


TourMenu tourMenu = new TourMenu(tourController);
BookingMenu bookingMenu = new BookingMenu(bookingController);
MainMenu mainMenu = new MainMenu(tourMenu, bookingMenu);
AuthMenu authMenu = new AuthMenu(userController, mainMenu);


try
{
    Console.WriteLine("Tour Reservation System Started!");

    authMenu.Show();
}
catch (OperationCanceledException)
{
    Console.WriteLine("Application closed.");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}