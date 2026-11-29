using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditTableDoor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "Sensors");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "Rexes");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "Relays");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "Readers");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "InteriorPushButtonOutput");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "InteriorPushButton");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "FollowerRelays");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "Doors");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.DropColumn(
                name: "vendor",
                schema: "core",
                table: "BreakGlasses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "Sensors",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "Rexes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "Relays",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "Readers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "vendor",
                schema: "core",
                table: "InteriorPushButtonOutput",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "vendor",
                schema: "core",
                table: "InteriorPushButton",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "FollowerRelays",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "Doors",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "vendor",
                schema: "core",
                table: "Buzzers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "vendor",
                schema: "core",
                table: "BreakGlasses",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
