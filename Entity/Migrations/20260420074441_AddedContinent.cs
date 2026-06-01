using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity.Migrations
{
    public partial class AddedContinent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Continent",
                table: "Countries",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "id",
                keyValue: 1,
                column: "Continent",
                value: "India");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "id",
                keyValue: 2,
                column: "Continent",
                value: "India");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "id",
                keyValue: 3,
                column: "Continent",
                value: "India");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Continent",
                table: "Countries");
        }
    }
}
