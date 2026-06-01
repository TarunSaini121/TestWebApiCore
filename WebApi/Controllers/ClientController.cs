using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Services.Contract;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class ClientController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ICity _city;
        private readonly ICity _city1;
        private readonly IConfiguration _config;
        private readonly Secret _secret;
        private readonly HttpClient _httpClient;

        public ClientController(IWebHostEnvironment environment, ICity city, ICity city1, IConfiguration config, IOptions<Secret> secret, HttpClient httpClient)
        {
            _environment = environment;
            _city = city;
            _city1 = city1;
            _config = config;
            _secret = secret.Value;
            _httpClient = httpClient;
        }

        [Route("CallHttpClientGet")]
        public async void CallHttpClientGet()
        {
            //var client = new HttpClient();
            //string apiUrl = "https://jsonplaceholder.typicode.com/posts/1";
            ////HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, apiUrl);
            //var response = await client.GetAsync(apiUrl);
            //var result = response.Content.ReadAsStringAsync();

            _city.CallServiceHttp();
        }
    }
}