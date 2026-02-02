using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RoyalVilla_API.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Villas",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "Occupancy",
                table: "Villas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Villas",
                columns: new[] { "Id", "CreatedDate", "Detail", "ImageURL", "Name", "Occupancy", "Rate", "SqrFt", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 13, 17, 17, 49, 352, DateTimeKind.Local).AddTicks(2498), "This is the Royal Villa", "", "Royal Villa", 4, 200.0, 550, null },
                    { 2, new DateTime(2026, 1, 13, 17, 17, 49, 353, DateTimeKind.Local).AddTicks(7540), "This is the Premium Pool Villa", "", "Premium Pool Villa", 4, 300.0, 550, null },
                    { 3, new DateTime(2026, 1, 13, 17, 17, 49, 353, DateTimeKind.Local).AddTicks(7557), "This is the Standard Villa", "", "Standard Villa", 4, 200.0, 350, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "Occupancy",
                table: "Villas");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Villas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
