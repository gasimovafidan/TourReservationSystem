using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Domain.Enums;

namespace TourReservationSystem.Domain.Entities
{
    public sealed class Booking:BaseEntity
    {
        public string CustomerName { get; set; }
        public int SeatCount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Active;
        public int TourId { get; set; }
        public Tour Tour { get; set; }

        public decimal PriceAtBooking { get; set; }

        public ICollection<BookingPriceDetail> PriceDetails { get; set; } = new List<BookingPriceDetail>();
    }
}