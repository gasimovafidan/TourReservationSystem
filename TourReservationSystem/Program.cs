using Microsoft.Extensions.DependencyInjection;
using TourReservationSystem.Application.Interfaces.Repositories;
using TourReservationSystem.Application.Interfaces.Services;
using TourReservationSystem.Application.Services;
using TourReservationSystem.Infrastructure.Data;
using TourReservationSystem.Infrastructure.Repos;


//var services= new ServiceCollection();//repo service registration collection
//services.AddDbContext<AppDbContext>();

//services.AddScoped<ITourRepository, TourRepository>();
//services.AddScoped<IBookingRepository, BookingRepository>();
//services.AddScoped<IUserRepository, UserRepository>();

//services.AddScoped<ITourService, TourService>();
//services.AddScoped<IBookingService, BookingService>();
//services.AddScoped<IUserService, UserService>();


//// building DI container
//var serviceProvider = services.BuildServiceProvider();

//// get services
//var tourService = serviceProvider.GetRequiredService<ITourService>();
//var bookingService = serviceProvider.GetRequiredService<IBookingService>();





AppDbContext appDbContext= new AppDbContext();


ITourRepository tourRepository = new TourRepository(appDbContext);
IBookingRepository bookingRepository = new BookingRepository(appDbContext);
IUserRepository userRepository = new UserRepository(appDbContext);


ITourService tourService = new TourService(tourRepository, bookingRepository);
IBookingService bookingService = new BookingService(tourRepository, bookingRepository);
IUserService userService = new UserService(userRepository);




Console.WriteLine("Tour Reservation System Started!");