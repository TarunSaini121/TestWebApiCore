using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApi.Models;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : Controller
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly Secret _secret;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IOptions<Secret> secret)
        {
            _logger = logger;
            _secret = secret.Value;
        }

        [Route("GetOptionPattern")]
        public IActionResult GetOptionPattern()
        {
            Secret secret = new Secret();
            secret.ClientSecretValue = _secret.ClientSecretValue;
            secret.ClientSecretKey = _secret.ClientSecretKey;

            return Ok(secret);
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> GetTest()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}