using System;
using System.Linq;
using TourReservationSystem.Domain.Entities;

namespace TourReservationSystem.Application.Helpers
{
    public static class BookingPriceCalculator
    {
        public static decimal CalculateTotalPrice(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            var details = booking.PriceDetails
                .Where(p => !p.IsDeleted)
                .ToList();

            if (details.Sum(p => p.SeatCount) != booking.SeatCount)
            {
                throw new InvalidOperationException(
                    "Booking price details are inconsistent.");
            }

            return details.Sum(p => p.SeatCount * p.UnitPrice);
        }

        public static decimal CalculateUpdatedPrice(
            Booking booking,
            int newSeatCount,
            decimal currentPrice)
        {
            ArgumentNullException.ThrowIfNull(booking);

            if (newSeatCount <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(newSeatCount));

            decimal totalPrice = CalculateTotalPrice(booking);

            int difference = newSeatCount - booking.SeatCount;

            if (difference > 0)
            {
                totalPrice += difference * currentPrice;
            }
            else if (difference < 0)
            {
                int seatsToRemove = -difference;

                var details = booking.PriceDetails
                    .Where(p => !p.IsDeleted)
                    .OrderByDescending(p => p.Id)
                    .ToList();

                foreach (var detail in details)
                {
                    if (seatsToRemove == 0)
                        break;

                    int removedSeats = Math.Min(
                        detail.SeatCount,
                        seatsToRemove);

                    totalPrice -= removedSeats * detail.UnitPrice;

                    seatsToRemove -= removedSeats;
                }
            }

            return totalPrice;
        }
    }
}