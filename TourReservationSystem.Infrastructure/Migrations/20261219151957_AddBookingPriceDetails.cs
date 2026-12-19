using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourReservationSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingPriceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BookingPriceDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SeatCount = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingPriceDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingPriceDetails_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingPriceDetails_BookingId",
                table: "BookingPriceDetails",
                column: "BookingId");

            migrationBuilder.Sql(@"
    INSERT INTO BookingPriceDetails
        (BookingId, SeatCount, UnitPrice, CreatedAt, IsDeleted)
    SELECT
        Id,
        SeatCount,
        PriceAtBooking,
        CreatedAt,
        0
    FROM Bookings;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingPriceDetails");
        }
    }
}
