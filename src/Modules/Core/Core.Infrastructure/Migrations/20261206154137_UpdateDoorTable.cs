using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDoorTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "timezone_id",
                schema: "core",
                table: "Buzzers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 1,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 2,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 3,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 4,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 5,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 6,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 7,
                column: "trigger_code_id",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 8,
                column: "trigger_code_id",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 9,
                column: "trigger_code_id",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 10,
                column: "trigger_code_id",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 11,
                column: "trigger_code_id",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 12,
                column: "trigger_code_id",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 13,
                column: "trigger_code_id",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerTypes",
                keyColumn: "id",
                keyValue: 9,
                column: "trigger_source_id",
                value: 12);

            migrationBuilder.CreateIndex(
                name: "IX_Buzzers_timezone_id",
                schema: "core",
                table: "Buzzers",
                column: "timezone_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Buzzers_TimeZones_timezone_id",
                schema: "core",
                table: "Buzzers",
                column: "timezone_id",
                principalSchema: "core",
                principalTable: "TimeZones",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buzzers_TimeZones_timezone_id",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.DropIndex(
                name: "IX_Buzzers_timezone_id",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.DropColumn(
                name: "timezone_id",
                schema: "core",
                table: "Buzzers");

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 1,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 2,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 3,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 4,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 5,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 6,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 7,
                column: "trigger_code_id",
                value: 77);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 8,
                column: "trigger_code_id",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 9,
                column: "trigger_code_id",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 10,
                column: "trigger_code_id",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 11,
                column: "trigger_code_id",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 12,
                column: "trigger_code_id",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerArgs",
                keyColumn: "id",
                keyValue: 13,
                column: "trigger_code_id",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "core",
                table: "TriggerTypes",
                keyColumn: "id",
                keyValue: 9,
                column: "trigger_source_id",
                value: 10);
        }
    }
}
