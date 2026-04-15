namespace Task_Sortech.Models;

public class Country
{
    public string CountryName { get; set; }

    public string CountryCode { get; set; }
    
    public bool Istemp { set; get; }=false;
    
    public DateTime? Dauration { get; set; }
}