using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExternalBuzzerAltr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "buzzer_off_procedure_externalId",
                schema: "core",
                table: "Buzzers",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "buzzer_off_trigger_externalId",
                schema: "core",
                table: "Buzzers",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "buzzer_on_procedure_externalId",
                schema: "core",
                table: "Buzzers",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "buzzer_on_trigger_externalId",
                schema: "core",
                table: "Buzzers",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "buzzer_off_procedure_externalId",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.DropColumn(
                name: "buzzer_off_trigger_externalId",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.DropColumn(
                name: "buzzer_on_procedure_externalId",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.DropColumn(
                name: "buzzer_on_trigger_externalId",
                schema: "core",
                table: "Buzzers");
        }
    }
}
