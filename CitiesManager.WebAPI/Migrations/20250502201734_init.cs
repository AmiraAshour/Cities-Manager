using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CitiesManager.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    CityID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.CityID);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "CityID", "CityName" },
                values: new object[,]
                {
                    { new Guid("06a08b23-1d91-4a26-8db5-6fa908d589d1"), "Minya" },
                    { new Guid("2e39449a-29c3-40d4-b4e1-ef4a3ae2c471"), "Aswan" },
                    { new Guid("34fcb3c1-15ef-4f44-a3a9-22f6a6e9dd1a"), "Zagazig" },
                    { new Guid("3f6c1a1f-87e6-41b3-b2a0-5a6e7f11ae59"), "Alexandria" },
                    { new Guid("7a6c9c4e-2d2f-4bde-8f1e-8b2c9cfa7c1e"), "Cairo" },
                    { new Guid("b4f3b1a7-26ad-45a7-9d2a-dbb8fdc4c5ec"), "Giza" },
                    { new Guid("b996b6e9-444f-4fc7-a930-b69b8e84a5ec"), "Fayoum" },
                    { new Guid("c7a12f44-19a3-4780-97e1-2ef7dfc04172"), "Mansoura" },
                    { new Guid("d6f2fd15-6d01-4c4e-8bb6-cd4c6b18ec1d"), "Luxor" },
                    { new Guid("f3d4d316-1baf-4f14-bc87-265e7e5fc7f7"), "Ismailia" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
