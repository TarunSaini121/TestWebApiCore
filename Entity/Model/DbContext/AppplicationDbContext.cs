using Entity.Model;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text;
public class AppplicationDbContext : DbContext
{
    public AppplicationDbContext(DbContextOptions<AppplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<Country> Countries { get; set; } = null!;

   protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var jsonData = File.ReadAllText(@"F:\project\TestWebApiCore\Entity\Model\CountryJson.json");
        var countryJsonData = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(jsonData);
        foreach(var item in countryJsonData!)
        modelBuilder.Entity<Country>().HasData(item);
    }

    public List<Country> GetCountryList()
    {
       return Countries.FromSqlRaw("EXECUTE sp_GetAllCountry").ToList();
    }

    public int sp_insertCountry(Country country)
    {
        SqlParameter[] sqlParameter = new SqlParameter[]
        {
            new SqlParameter("@name", country.name),
            new SqlParameter("@Continent", country.Continent),
            new SqlParameter("@IsAsia", country.IsAsia)
        };

        return Database.ExecuteSqlRaw("Execute sp_insertCountry @name, @Continent, @IsAsia, sqlParameter");
    }




}
