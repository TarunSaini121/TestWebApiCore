using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity.Migrations
{
    public partial class CreateSP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string sp_GetCountries = @"
            CREATE PROCEDURE sp_GetAllCountry
             AS BEGIN
                Select * From Countries
             END
                    ";
            migrationBuilder.Sql(sp_GetCountries);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string sp_dropCountries = @"DROP PROCEDURE sp_GetAllCountry()";
            migrationBuilder.Sql(sp_dropCountries);
        }
    }
}
