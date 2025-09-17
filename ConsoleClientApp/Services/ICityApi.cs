namespace ConsoleClientApp.Services;

public interface ICityApi
{
    Task<CityInfo> GetCityAsync(int cityId, string countryCode);
}

public class MockCityApi : ICityApi
{
    private readonly Dictionary<(int, string), CityInfo> _cities = new()
    {
        { (1, "US"), new CityInfo { Id = 1, Name = "New York", Lat = 40.7128, Lng = -74.0060, Country = "United States" } },
        { (2, "UK"), new CityInfo { Id = 2, Name = "London", Lat = 51.5074, Lng = -0.1278, Country = "United Kingdom" } },
        { (3, "JP"), new CityInfo { Id = 3, Name = "Tokyo", Lat = 35.6762, Lng = 139.6503, Country = "Japan" } }
    };

    public Task<CityInfo> GetCityAsync(int cityId, string countryCode)
    {
        if (_cities.TryGetValue((cityId, countryCode), out var city))
        {
            Console.WriteLine($"[CityApi] Fetched city: {city.Name}");
            return Task.FromResult(city);
        }

        return Task.FromResult(new CityInfo
        {
            Id = cityId,
            Name = "Unknown City",
            Lat = 0,
            Lng = 0,
            Country = countryCode
        });
    }
}