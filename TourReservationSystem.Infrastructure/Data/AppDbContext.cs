using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Infrastructure.Data
{
    public class AppDbContext:DbContext
    {

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(Localdb)\\MSSQLLocalDB;Database=TourReservationDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
