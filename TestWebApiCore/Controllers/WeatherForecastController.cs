using Entity.Model;
using Microsoft.AspNetCore.Mvc;

namespace TestWebApiCore.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly AppplicationDbContext _dbContext;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, AppplicationDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;

    }

        //[HttpGet(Name = "GetWeatherForecast")]
        //public IEnumerable<WeatherForecast> Get()
        //{
        //    string value = _dbContext.Countries.FirstOrDefault().name;
        //    return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //    {
        //        Date = DateTime.Now.AddDays(index),
        //        TemperatureC = Random.Shared.Next(-20, 55),
        //        Summary = Summaries[Random.Shared.Next(Summaries.Length)],
        //        Name = value
        //    })
        //    .ToArray();
        //}

        [HttpGet(Name = "GetCountry")]
        public IEnumerable<Country> Get()
        {
            return _dbContext.GetCountryList();


        }

        [HttpPost(Name = "AddCountry")]
        public int AddCountry(Country country)
        {
            // _dbContext.Countries.Add(country);
            //_dbContext.SaveChanges();
            //return country;

            return _dbContext.sp_insertCountry(country);
            
        }

        [HttpPut(Name = "UpdateCountry")]
        public Country UpdateCountry(Country country)
        {
            var dbcounty = _dbContext.Countries.FirstOrDefault(x => x.id == country.id);
            if(dbcounty != null)
            {
                dbcounty.name = country.name;
                dbcounty.Continent = country.Continent;
                dbcounty.IsAsia = country.IsAsia;
            }
            _dbContext.SaveChanges();
            return country;

        }

        [HttpPatch(Name = "UpdateCountryProperty")]
        public Country UpdateCountryProperty(int id, string name)
        {
            var dbcounty = _dbContext.Countries.FirstOrDefault(x => x.id == id);
            if (dbcounty != null)
            {
                dbcounty.name = name;
            }
            _dbContext.SaveChanges();
            var dbcountyLatest = _dbContext.Countries.FirstOrDefault(x => x.id == id);
            return dbcountyLatest;

        }

        [HttpDelete(Name = "DeleteCountry")]
        public Country UpdateCountryProperty(int id)
        {
            var dbcounty = _dbContext.Countries.FirstOrDefault(x => x.id == id);
            if (dbcounty != null)
            {
                _dbContext.Countries.Remove(dbcounty);
                _dbContext.SaveChanges();
            }
            return dbcounty;

        }
    }
}