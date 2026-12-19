namespace TourReservationSystem.Domain.Entities
{
    public sealed class BookingPriceDetail : BaseEntity
    {
        public int BookingId { get; set; }

        public Booking Booking { get; set; } = null!;

        public int SeatCount { get; set; }

        public decimal UnitPrice { get; set; }
    }
}