namespace Services.Contract;

public interface ICity
{
    List<string> GetCities();
    void CallServiceHttp();
}
