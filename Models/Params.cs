namespace Task_Sortech.Models;

public class Params
{
    public int PageNumber { get; set; }

    private int _PageSize = 3;
    
    public int PageSize
    {
        get => _PageSize;
        set => _PageSize = (value<3)? 3:value;
    }
    
    public string CountryName { get; set; }

    public string CountryCode { get; set; }
}