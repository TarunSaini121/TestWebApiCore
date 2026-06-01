using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity.Migrations
{
    public partial class InsertCountrySP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string sp_insertCountry = @"
            CREATE PROCEDURE sp_insertCountry
               (@name varchar(50), @Continent varchar(50), @IsAsia bit)
             AS BEGIN
                INSERT INTO Countries (name, Continent, IsAsia)
                    VALUES (@name, @Continent, @IsAsia)
             END
                    ";
            migrationBuilder.Sql(sp_insertCountry);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string sp_dropCountries = @"DROP PROCEDURE sp_insertCountry";
            migrationBuilder.Sql(sp_dropCountries);
        }
    }
}
