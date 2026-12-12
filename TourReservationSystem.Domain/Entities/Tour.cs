using System;
using System.Collections.Generic;
using System.Text;

namespace TourReservationSystem.Domain.Entities
{
    public sealed class Tour:BaseEntity
    {
        public string Name { get; set; }
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
