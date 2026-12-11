using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftLite.TripService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPickupCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PickupLatitude",
                table: "Trips",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PickupLongitude",
                table: "Trips",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PickupLatitude",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "PickupLongitude",
                table: "Trips");
        }
    }
}
