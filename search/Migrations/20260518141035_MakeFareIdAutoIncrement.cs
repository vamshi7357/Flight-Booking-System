using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace search.Migrations
{
    /// <inheritdoc />
    public partial class MakeFareIdAutoIncrement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE [Fares] DROP CONSTRAINT [PK_Fares];
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Fares] DROP COLUMN [FareId];
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Fares] ADD [FareId] int IDENTITY(1,1) NOT NULL;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE [Fares] ADD CONSTRAINT [PK_Fares] PRIMARY KEY ([FareId]);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "FareId",
                table: "Fares",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }
    }
}
