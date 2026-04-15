
using Task_Sortech.Interfaces;
using Task_Sortech.Models;

namespace Task_Sortech;

public class IpGeoService:IIpGeoService
{
    private readonly string APIKey;
    public IpGeoService(IConfiguration configuration)
    {
        APIKey = configuration.GetSection("APIKey").Value;
    }

    public async Task<GeoLocation> GetIpData(string ip)
    {
        var Url =
            $"https://api.ipgeolocation.io/v3/ipgeo?apiKey={APIKey}&ip={ip}&fields=location.country_code2,location.country_name";
        HttpClient client = new HttpClient();

        var response = await client.GetFromJsonAsync<GeoLocation>(Url);
        return response;
    }
}

