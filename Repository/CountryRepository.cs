using System.Collections.Concurrent;
using Task_Sortech.Helper;
using Task_Sortech.Models;
using Task_Sortech.Repository.Interfaces;

namespace Task_Sortech.Repository;
public class CountryRepository:ICountryRepository
{
    
        private ConcurrentDictionary<string, Country> countries=new();
        private readonly ILogger<CountryRepository> _logger;
        public CountryRepository(ILogger<CountryRepository> logger)
        {
            SeedData.AddData(countries);
            _logger = logger;
        }
        public bool AddCountry(Country country)
        {
            return countries.TryAdd(country.CountryCode, country);
        }
    
        public bool DeleteCountry(string countryCode)
        {
            return countries.TryRemove(countryCode, out _);
        }
    
        public PaginatedList<Country> GetAll(Params param)
        {
            var query=countries.Values.AsQueryable();
            
            if(!string.IsNullOrEmpty(param.CountryCode))
                query = query.Where(x => x.CountryCode == param.CountryCode);
            if(!string.IsNullOrEmpty(param.CountryName))
                query = query.Where(x => x.CountryName.Contains(param.CountryName));
            
            return PaginatedList<Country>.Create(query, param.PageNumber, param.PageSize);
            
        }

        public void RemoveTempExpCountry()
        {
            foreach (var country in  countries.ToArray())
            {
                if (country.Value.Istemp && country.Value.Dauration!=null && country.Value.Dauration <= DateTime.Now)
                    countries.TryRemove(country.Key, out _);
            }
        }
    
        public bool IsCountryExist(string CountryCode)
        {
            return countries.ContainsKey(CountryCode);
        }
}