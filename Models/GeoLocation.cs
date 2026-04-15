namespace Task_Sortech.Models;

public class GeoLocation
{
    public string ip { get; set; }
    public LocationInfo location { get; set; }
}

public class LocationInfo
{
    public string country_code2 { get; set; }

    public string country_name { get; set; }
}