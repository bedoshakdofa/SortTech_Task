namespace Task_Sortech.Models;

public class BlockAttemptLog
{
    public string IPAddress { get; set; }
    public DateTime Timestamp { get; set; }
    public string CountryCode { get; set; }
    public bool isBlocked { get; set; } = false;
    public string UserAgent { get; set; }
}