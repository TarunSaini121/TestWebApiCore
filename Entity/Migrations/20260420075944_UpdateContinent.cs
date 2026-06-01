using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity.Migrations
{
    public partial class UpdateContinent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAsia",
                table: "Countries",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "Continent", "IsAsia" },
                values: new object[] { "Asia", true });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "Continent", "IsAsia" },
                values: new object[] { "Asia", true });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "Continent", "IsAsia" },
                values: new object[] { "Asia", true });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAsia",
                table: "Countries");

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
    }
}
