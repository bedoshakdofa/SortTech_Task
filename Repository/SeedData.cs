using System.Collections.Concurrent;
using Task_Sortech.Models;
namespace Task_Sortech.Repository;

public static class SeedData
{
    public static void  AddData(ConcurrentDictionary<string, Country> countries)
    {
        var initialCountries = new List<Country>
        {
            new Country { CountryCode = "EG", CountryName = "Egypt" },
            new Country { CountryCode = "US", CountryName = "United States" },
            new Country { CountryCode = "UK", CountryName = "United Kingdom" },
            new Country { CountryCode = "FR", CountryName = "France" },
            new Country { CountryCode = "DE", CountryName = "Germany" },
            new Country { CountryCode = "IT", CountryName = "Italy" },
            new Country { CountryCode = "ES", CountryName = "Spain" },
            new Country { CountryCode = "CA", CountryName = "Canada" },
            new Country { CountryCode = "AU", CountryName = "Australia" },
            new Country { CountryCode = "JP", CountryName = "Japan" }
        };

        foreach (var country in initialCountries)
        {
            countries.TryAdd(country.CountryCode, country);
        }
        
    }
}