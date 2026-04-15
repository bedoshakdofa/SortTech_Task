using Task_Sortech.Models;

namespace Task_Sortech.Interfaces;

public interface IIpGeoService
{
    Task<GeoLocation> GetIpData(string ip);
}