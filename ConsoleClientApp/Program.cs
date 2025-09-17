using MapperFramework;
using Microsoft.Extensions.DependencyInjection;
using ConsoleClientApp.Services;

namespace ConsoleClientApp;

// Final entity we want to map to
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int BirthYear { get; set; }
    public int CityId { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string CityFullName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

// Pre-processed input/input DTO instance (class definition and actual instance needs to be provided by user of the library)
public class PersonInput
{
    public InputField<int> Id { get; set; } = InputField<int>.Missing();
    public InputField<string> FullName { get; set; } = InputField<string>.Missing();
    public InputField<int> Age { get; set; } = InputField<int>.Missing();
    public InputField<int> CityId { get; set; } = InputField<int>.Missing();
    public InputField<string> CountryCode { get; set; } = InputField<string>.Missing();
}

// Custom context entity passed from mapping to mapping via which additional context/data can be shared across different mappings (class definition to be provided by library user)
public class PersonCustomContext
{
    public CityInfo? City { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public class CityInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string Country { get; set; } = string.Empty;
}


class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== MiniMapper Framework Demo ===\n");

        var services = new ServiceCollection()
            .AddSingleton<ICityApi, MockCityApi>()
            .AddSingleton<IDateTimeProvider, SystemDateTimeProvider>()
            .BuildServiceProvider();

        var builder = new EntityMappingBuilder<Person, PersonInput, PersonCustomContext>();

        var mapping = builder
            .MapProperty(p => p.Id, ctx =>
            {
                Console.WriteLine("[Mapping] Processing Id");
                return ctx.Input.Id.Exists ? ctx.Input.Id.Value : 0;
            })
            .MapProperty(p => p.Name, ctx =>
            {
                Console.WriteLine("[Mapping] Processing Name");
                return ctx.Input.FullName.Exists ? ctx.Input.FullName.Value! : "Unknown";
            })
            .MapProperty(p => p.Age, ctx =>
            {
                Console.WriteLine("[Mapping] Processing Age");
                return ctx.Input.Age.Exists ? ctx.Input.Age.Value : 0;
            })
            .MapProperty<int, IDateTimeProvider>(p => p.BirthYear, (ctx, dateProvider) =>
            {
                Console.WriteLine("[Mapping] Processing BirthYear (depends on Age)");
                var age = ctx.Target.Age;
                ctx.CustomContext.ProcessedAt = dateProvider.Now;
                return dateProvider.Now.Year - age;
            }, p => p.Age)
            .MapProperty(p => p.CountryCode, ctx =>
            {
                Console.WriteLine("[Mapping] Processing CountryCode");
                return ctx.Input.CountryCode.Exists ? ctx.Input.CountryCode.Value! : "XX";
            })
            .MapPropertyAsync<int, ICityApi>(p => p.CityId, async (ctx, api) =>
            {
                Console.WriteLine("[Mapping] Processing CityId (async with API call)");
                if (!ctx.Input.CityId.Exists) return 0;

                var id = ctx.Input.CityId.Value;
                var country = ctx.Target.CountryCode;

                var city = await api.GetCityAsync(id, country);
                ctx.CustomContext.City = city;
                return id;
            }, p => p.CountryCode)
            .MapProperty(p => p.Latitude, ctx =>
            {
                Console.WriteLine("[Mapping] Processing Latitude (depends on CityId)");
                return ctx.CustomContext.City?.Lat ?? 0;
            }, p => p.CityId)
            .MapProperty(p => p.Longitude, ctx =>
            {
                Console.WriteLine("[Mapping] Processing Longitude (depends on CityId)");
                return ctx.CustomContext.City?.Lng ?? 0;
            }, p => p.CityId)
            .MapProperty(p => p.CityFullName, ctx =>
            {
                Console.WriteLine("[Mapping] Processing CityFullName (depends on CityId and CountryCode)");
                var city = ctx.CustomContext.City;
                var country = ctx.Target.CountryCode;
                return city != null ? $"{city.Name}, {city.Country} ({country})" : "Unknown Location";
            }, p => p.CityId, p => p.CountryCode)
            .MapProperty<string, IDateTimeProvider>(p => p.Description, (ctx, dateProvider) =>
            {
                Console.WriteLine("[Mapping] Processing Description (depends on multiple fields)");
                var name = ctx.Target.Name;
                var age = ctx.Target.Age;
                var cityName = ctx.CustomContext.City?.Name ?? "Unknown";
                return $"{name} is {age} years old and lives in {cityName}. Processed at {dateProvider.Now:HH:mm:ss}";
            }, p => p.Name, p => p.Age, p => p.CityId)
            .Build();

        Console.WriteLine("Simulating CSV/Excel data parsing into custom input entity:\n");

        var input = new PersonInput
        {
            Id = InputField<int>.FromRaw("42", int.Parse),
            FullName = InputField<string>.FromRaw("Alice Johnson", s => s),
            Age = InputField<int>.FromRaw("30", int.Parse),
            CityId = InputField<int>.FromRaw("2", int.Parse),
            CountryCode = InputField<string>.FromRaw("UK", s => s)
        };

        Console.WriteLine("Input data:");
        Console.WriteLine($"  Id: {(input.Id.Exists ? input.Id.Raw : "missing")}");
        Console.WriteLine($"  FullName: {(input.FullName.Exists ? input.FullName.Raw : "missing")}");
        Console.WriteLine($"  Age: {(input.Age.Exists ? input.Age.Raw : "missing")}");
        Console.WriteLine($"  CityId: {(input.CityId.Exists ? input.CityId.Raw : "missing")}");
        Console.WriteLine($"  CountryCode: {(input.CountryCode.Exists ? input.CountryCode.Raw : "missing")}");
        Console.WriteLine();

        Console.WriteLine("Starting mapping:\n");
        var person = await mapping.MapAsync(input, services);

        Console.WriteLine("\n=== Mapped Result ===");
        Console.WriteLine($"Id: {person.Id}");
        Console.WriteLine($"Name: {person.Name}");
        Console.WriteLine($"Age: {person.Age}");
        Console.WriteLine($"BirthYear: {person.BirthYear}");
        Console.WriteLine($"CityId: {person.CityId}");
        Console.WriteLine($"CountryCode: {person.CountryCode}");
        Console.WriteLine($"Latitude: {person.Latitude}");
        Console.WriteLine($"Longitude: {person.Longitude}");
        Console.WriteLine($"CityFullName: {person.CityFullName}");
        Console.WriteLine($"Description: {person.Description}");
    }
}