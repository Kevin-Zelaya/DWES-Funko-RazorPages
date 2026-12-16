using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FunkoPages.Migrations
{
    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    public partial class contador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VisitsNumber",
                table: "Funkos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 1L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 2L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 3L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 4L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 5L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 6L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 7L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 8L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 9L,
                column: "VisitsNumber",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Funkos",
                keyColumn: "Id",
                keyValue: 10L,
                column: "VisitsNumber",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VisitsNumber",
                table: "Funkos");
        }
    }
}
