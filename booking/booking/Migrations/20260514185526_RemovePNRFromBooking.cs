using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace booking.Migrations
{
    /// <inheritdoc />
    public partial class RemovePNRFromBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PNR",
                table: "Bookings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PNR",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
