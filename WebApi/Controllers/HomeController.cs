using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Services.Contract;
using WebApi.Models;
using WebApi.Filters;
using WebApi.Filters.ServiceFilter;
using WebApi.Filters.AttributeFilter;
using WebApi.Filters.FactoryFilter;

namespace WebApi.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ICity _city;
        private readonly ICity _city1;
        private readonly IConfiguration _config;
        private readonly Secret _secret;
        private readonly ILogger<HomeController> _logger;
        public HomeController(IWebHostEnvironment environment, ICity city, ICity city1, IConfiguration config, IOptions<Secret> secret, ILogger<HomeController> logger)
        {
            _environment = environment;
            _city = city;
            _city1 = city1;
            _config = config;
            _secret = secret.Value;
            _logger = logger;
        }

        [Route("GetAllCities")]
        [ServiceFilter(typeof(ActionServiceFilter))]
        [ActionAttributeFilter]
        [FactoryFilter(33)]
        public IActionResult GetAllCities()
        {
            _logger.LogInformation("Get All Cities Method started");
            List<string> allCities = _city.GetCities();
            List<string> allCities1 = _city1.GetCities();
            var secretkey = _config["SecretKey"];
            var clientSecretValue = _config["Secret:ClientSecretValue"];
            allCities.Add(secretkey);
            allCities.Add(clientSecretValue);


            var secret = _config.GetSection("Secret").Get<Secret>();
            allCities1.Add(secret.ClientSecretKey);
            allCities1.Add(secret.ClientSecretValue);

            Secret secretBind = new Secret();
            _config.GetSection("Secret").Bind(secretBind);
            var clientSecretKeyBind = secretBind.ClientSecretKey;
            var clientSecretValueBind = secretBind.ClientSecretValue;

            var clientSecretFromIOptionKey = _secret.ClientSecretKey;
            var clientSecretFromIOptionValue = _secret.ClientSecretValue;
            _logger.LogInformation("Get All Cities Method completed");
            _logger.LogInformation("Get All Cities Error Log");
            return Ok(allCities.Union(allCities1));
        }

        [Route("GetAllCitiesFromService")]
        [TypeFilter(typeof(ActionFilter), Arguments = new Object[] {10})]
        public IActionResult GetAllCitiesFromService([FromServices] ICity _cityFromService)
        {
            _logger.LogInformation("GetAllCities From Method called");
            var allCities = _cityFromService.GetCities();
            return Ok(allCities);
        }



        [Route("index/{Id:int}")]
        public IActionResult IndexTest([FromQuery] string? Name, Person person)
        {
            var a = Convert.ToInt32(ControllerContext.HttpContext.Request.RouteValues["id"]);
            return Content($"Index Method Called with id : {a} and Name : {Name} and Person Model binding are {person.Name} and {person.Id}", "text/html");
        }

        [Route("index")]
        public IActionResult IndexTest1([FromBody]Person person)
        {
            if (!ModelState.IsValid)
            {
                List<string> errorList = new List<string>();
                //foreach( var value  in ModelState.Values)
                //{
                //    foreach(var item in value.Errors)
                //    {
                //        errorList.Add(item.ErrorMessage);
                //    }
                //}

                errorList = ModelState.Values.SelectMany(x => x.Errors).Select(y => y.ErrorMessage).ToList();

                string error = string.Join("\n", errorList);

                return BadRequest(error);
            }
            var a = person.Name;
            var b = person.Id;
            return Content($"Person Model binding are {a} and {b}", "text/html");
        }

        //[Route("index/id")]
        //public IActionResult Index()
        //{
        //    return Content("Index Method Called", "text/html");
        //}

        [Route("Home/Index")]
        public IActionResult Index()
        {
            return Content("Index Method Called", "text/html");
        }

        [Route("Home/JsonResult")]
        public IActionResult IndexJsonResult()
        {
            Person person = new Person { Id = 1, Name = "Tarun Saini" };
            return Json(person);
        }

        [Route("Home/FileResult")]
        public IActionResult IndexFileResult()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes("wwwroot/CountryJson.json");
            return File(fileBytes, "application/json");
        }

        [Route("FileResult")]
        public IActionResult FileResult()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes("wwwroot/CountryJson.json");
            return File(fileBytes, "application/json");
        }


        [Route("VirtualFileResult")]
        public IActionResult IndexVirtualFileResult()
        {
            //return new VirtualFileResult("CountryJson.json", "application/json");
            //return RedirectToAction("Home/FileResult", "Home", true);
            //return Redirect("PhysicalFileResult");
            return RedirectToAction("FileResult", "Home", false);
            //return RedirectToAction("FileResult", "Home", true);
            //return RedirectToAction("Home/FileResult");
            //return LocalRedirect("Home/FileResult");
            //return RedirectPermanent("Home/FileResult");
        }

        [Route("PhysicalFileResult")]
        public IActionResult PhysicalFileResult()
        {
            return new PhysicalFileResult(_environment.ContentRootPath + "/MyAssets/CountryJson - Copy.json", "application/json");
        }
    }
}
