using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "id", "name" },
                values: new object[] { 1, "India" });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "id", "name" },
                values: new object[] { 2, "Pakistan" });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "id", "name" },
                values: new object[] { 3, "China" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
