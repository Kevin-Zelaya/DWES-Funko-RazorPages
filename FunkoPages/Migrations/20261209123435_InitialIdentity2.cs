using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FunkoPages.Migrations
{
    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    public partial class InitialIdentity2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: "Aq55epDEtgl");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: "g91hBxH0qSj");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: "RDCVrFutXdE");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DeleteAT", "Description", "IsDelete", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { "D1sN3y-5QwX", null, "Figuras Funko de personajes clásicos y modernos de Disney.", false, "Disney", null },
                    { "P3l1C-7QwZ", null, "Figuras Funko de películas y series de televisión.", false, "Películas y series", null },
                    { "V1d30G-8KpZ", null, "Figuras Funko de personajes del mundo de los videojuegos.", false, "Videojuegos", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: "D1sN3y-5QwX");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: "P3l1C-7QwZ");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: "V1d30G-8KpZ");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DeleteAT", "Description", "IsDelete", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { "Aq55epDEtgl", null, "Figuras Funko de personajes del mundo de los videojuegos.", false, "Videojuegos", null },
                    { "g91hBxH0qSj", null, "Figuras Funko de personajes clásicos y modernos de Disney.", false, "Disney", null },
                    { "RDCVrFutXdE", null, "Figuras Funko de películas y series de televisión.", false, "Películas y series", null }
                });
        }
    }
}
