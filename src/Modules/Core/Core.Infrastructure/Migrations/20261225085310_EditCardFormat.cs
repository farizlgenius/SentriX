using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditCardFormat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "flag",
                schema: "core",
                table: "CardFormats",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<int>(
                name: "offset",
                schema: "core",
                table: "CardFormats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "CardFormats",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "flag", "offset" },
                values: new object[] { (short)0, 0 });

            migrationBuilder.UpdateData(
                schema: "core",
                table: "CardFormats",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "flag", "offset" },
                values: new object[] { (short)0, 0 });

            migrationBuilder.UpdateData(
                schema: "core",
                table: "CardFormats",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "flag", "offset" },
                values: new object[] { (short)0, 0 });

            migrationBuilder.UpdateData(
                schema: "core",
                table: "CoreEntities",
                keyColumn: "id",
                keyValue: 29,
                column: "entity",
                value: "CARDFORMAT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "flag",
                schema: "core",
                table: "CardFormats");

            migrationBuilder.DropColumn(
                name: "offset",
                schema: "core",
                table: "CardFormats");

            migrationBuilder.UpdateData(
                schema: "core",
                table: "CoreEntities",
                keyColumn: "id",
                keyValue: 29,
                column: "entity",
                value: "CARD_FORMAT");
        }
    }
}
