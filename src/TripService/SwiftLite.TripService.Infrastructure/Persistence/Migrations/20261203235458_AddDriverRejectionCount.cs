using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftLite.TripService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverRejectionCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DriverRejectionCount",
                table: "Trips",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DriverRejectionCount",
                table: "Trips");
        }
    }
}
