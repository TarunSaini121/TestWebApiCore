using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Services.Contract;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class AccountController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ICity _city;
        private readonly ICity _city1;
        private readonly IConfiguration _config;
        private readonly Secret _secret;
        public AccountController(IWebHostEnvironment environment, ICity city, ICity city1, IConfiguration config, IOptions<Secret> secret)
        {
            _environment = environment;
            _city = city;
            _city1 = city1;
            _config = config;
            _secret = secret.Value;
        }

        [Route("GetIOption")]
        public IActionResult GetAllCities()
        {
            Secret secret = new Secret();
            
            secret.ClientSecretKey = _secret.ClientSecretKey;
            secret.ClientSecretValue = _secret.ClientSecretValue;
            return Ok(secret);
        }

    }
}