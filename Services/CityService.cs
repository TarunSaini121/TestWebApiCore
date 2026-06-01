using Services.Contract;
namespace Services;

public class CityService : ICity
{
    private List<string> _cities;
    private Guid _id;

    public CityService()
    {
        _cities = new List<string>();  
        _id = Guid.NewGuid();
    }

    public List<string> GetCities()
    {
        _cities = new List<string> { "India", "China" };
        return _cities;
    }
    public async void CallServiceHttp()
    {
        string apiUrl = "https://jsonplaceholder.typicode.com/posts/1";

        var client = new HttpClient();
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
        {
            RequestUri = new Uri(apiUrl),
            Method = HttpMethod.Get
        };
        HttpResponseMessage response = await client.SendAsync(httpRequestMessage);
        var result = response.Content.ReadAsStringAsync();
    }
}
