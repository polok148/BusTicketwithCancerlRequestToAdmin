using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bus_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class AddTripIdFieldsToBookingSatsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TripId",
                table: "BookingSeats",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BookingSeats_TripId",
                table: "BookingSeats",
                column: "TripId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingSeats_Trips_TripId",
                table: "BookingSeats",
                column: "TripId",
                principalTable: "Trips",
                principalColumn: "TripId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingSeats_Trips_TripId",
                table: "BookingSeats");

            migrationBuilder.DropIndex(
                name: "IX_BookingSeats_TripId",
                table: "BookingSeats");

            migrationBuilder.DropColumn(
                name: "TripId",
                table: "BookingSeats");
        }
    }
}
