using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace search.Migrations
{
    /// <inheritdoc />
    public partial class MakeFlightIdAutoIncrement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server cannot ALTER a column to add IDENTITY — must drop FK, recreate column, restore FK
            migrationBuilder.Sql(@"
                ALTER TABLE [Fares] DROP CONSTRAINT [FK_Fares_Flights_FlightId];
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Flights] DROP CONSTRAINT [PK_Flights];
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Flights] DROP COLUMN [FlightId];
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Flights] ADD [FlightId] int IDENTITY(1,1) NOT NULL;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Flights] ADD CONSTRAINT [PK_Flights] PRIMARY KEY ([FlightId]);
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Fares] ADD CONSTRAINT [FK_Fares_Flights_FlightId]
                    FOREIGN KEY ([FlightId]) REFERENCES [Flights]([FlightId]) ON DELETE CASCADE;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "FlightId",
                table: "Flights",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }
    }
}
