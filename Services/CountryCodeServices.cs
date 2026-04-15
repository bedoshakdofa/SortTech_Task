using System.Text.Json;
using Task_Sortech.Models;

namespace Task_Sortech;

public class CountryCodeServices
{
    //public HashSet<string> AllCountryCodes = new();
    public Dictionary<string, string> AllCountryCodes = new();

    public async Task IntializeAsync()
    {
        HttpClient client = new HttpClient();
        
        var response2=  await client.GetFromJsonAsync<List<JsonElement>>("https://restcountries.com/v3.1/all?fields=cca2,name");
        foreach (var code in response2)
        {
            var countryCode=code.GetProperty("cca2").GetString();
            var countryname=code.GetProperty("name").GetProperty("common").GetString();
            
            if (!string.IsNullOrWhiteSpace(countryCode))
                AllCountryCodes.Add(countryCode,countryname);
        }
    }

    public string FindByCode(string CountryCode)
    {
        var result = AllCountryCodes.FirstOrDefault(x=>x.Key==CountryCode).Value;
        return result;
    }
}