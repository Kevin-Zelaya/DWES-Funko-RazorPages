using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FunkoPages.Migrations
{
    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    public partial class InitialIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RefreshToken = table.Column<string>(type: "text", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteAT = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    RoleId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Funkos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Franchise = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    SupplierId = table.Column<string>(type: "text", nullable: false),
                    CategoryId = table.Column<string>(type: "text", nullable: true),
                    Exclusive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Price = table.Column<double>(type: "double precision", nullable: false),
                    Imagen = table.Column<string>(type: "text", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteAT = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funkos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Funkos_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DeleteAT", "Description", "IsDelete", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { "aB3_xY7-kL9", null, "Figuras Funko de series y películas de anime.", false, "Anime", null },
                    { "Aq55epDEtgl", null, "Figuras Funko de personajes del mundo de los videojuegos.", false, "Videojuegos", null },
                    { "D1sN3y-5QwZ", null, "Figuras Funko de héroes y villanos de DC Comics.", false, "DC Comics", null },
                    { "g91hBxH0qSj", null, "Figuras Funko de personajes clásicos y modernos de Disney.", false, "Disney", null },
                    { "M4rV3l_82-X", null, "Figuras Funko de superhéroes y personajes de Marvel.", false, "Marvel", null },
                    { "RDCVrFutXdE", null, "Figuras Funko de películas y series de televisión.", false, "Películas y series", null }
                });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1L, "aB3_xY7-kL9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "DC Comics", "/uploads/funkos/default.png", "Batman", 1, 14.99, "6aee3ce4035ea0d4b4a44432", null },
                    { 2L, "aB3_xY7-kL9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Marvel", "/uploads/funkos/default.png", "Spider-Man", 3, 16.989999999999998, "6aee3ce4035ea0d4b4a44432", null }
                });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Exclusive", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[] { 3L, "aB3_xY7-kL9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, true, "Marvel", "/uploads/funkos/default.png", "Iron Man", 4, 19.989999999999998, "6aee3ce4035ea0d4b4a44432", null });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[] { 4L, "aB3_xY7-kL9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Naruto", "/uploads/funkos/default.png", "Naruto Uzumaki", 71, 15.99, "6aee3ce4035ea0d4b4a44432", null });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Exclusive", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[] { 5L, "aB3_xY7-kL9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, true, "Dragon Ball Z", "/uploads/funkos/default.png", "Goku", 10, 21.989999999999998, "6aee3ce4035ea0d4b4a44432", null });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[,]
                {
                    { 6L, "aB3_xY7-kL9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Disney", "/uploads/funkos/default.png", "Mickey Mouse", 1, 12.99, "6aee3ce4035ea0d4b4a44432", null },
                    { 7L, "M4rV3l_82-X", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Star Wars", "/uploads/funkos/default.png", "Darth Vader", 1, 18.989999999999998, "6aee3ce4035ea0d4b4a44432", null },
                    { 8L, "M4rV3l_82-X", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "The Legend of Zelda", "/uploads/funkos/default.png", "Link", 89, 17.989999999999998, "6aee3ce4035ea0d4b4a44432", null }
                });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Exclusive", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[] { 9L, "D1sN3y-5QwZ", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, true, "Harry Potter", "/uploads/funkos/default.png", "Harry Potter", 1, 22.989999999999998, "6aee3ce4035ea0d4b4a44432", null });

            migrationBuilder.InsertData(
                table: "Funkos",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeleteAT", "Franchise", "Imagen", "Name", "Number", "Price", "SupplierId", "UpdatedAt" },
                values: new object[] { 10L, "D1sN3y-5QwZ", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Pokémon", "/uploads/funkos/default.png", "Pikachu", 353, 13.99, "6aee3ce4035ea0d4b4a44432", null });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Funkos_CategoryId",
                table: "Funkos",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Funkos_Name",
                table: "Funkos",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Funkos");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
