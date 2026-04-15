using System.Net;
using Microsoft.AspNetCore.Mvc;
using Task_Sortech.Interfaces;
using Task_Sortech.Models;
using Task_Sortech.Repository;
using Task_Sortech.Repository.Interfaces;

namespace Task_Sortech.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class IpController:ControllerBase
{
    private readonly IIpGeoService _ipGeoService;
    private readonly ICountryRepository _countryRepository;
    private readonly ILogRepository _logRepository;
    public IpController(IIpGeoService ipGeoService, ICountryRepository countryRepository, ILogRepository logRepository)
    {
       _ipGeoService = ipGeoService; 
       _countryRepository = countryRepository;
       _logRepository = logRepository;
    }
    
    [HttpGet("lookup")]
    public async Task<ActionResult> IpLookUp([FromQuery]string ip)
    {
        if (string.IsNullOrEmpty(ip))
            ip=HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()?? HttpContext.Connection.RemoteIpAddress?.ToString();
            
        if (!IPAddress.TryParse(ip, out var _))
            return BadRequest("Invalid IP"); 
        var data=await _ipGeoService.GetIpData(ip);
        return Ok(data);
    }

    [HttpGet("check-block")]
    public async Task<ActionResult> IpBlockCheck()
    {
        var ip=HttpContext.Request.Headers["X-Forwarded-For"];
        
        if (!IPAddress.TryParse(ip, out var _))
            return BadRequest("Invalid IP"); 
        
        var data=await _ipGeoService.GetIpData(ip);
        
        var newlog = new BlockAttemptLog
        {
            isBlocked = _countryRepository.IsCountryExist(data.location.country_code2),
            CountryCode =  data.location.country_code2,
            IPAddress = data.ip,
            Timestamp =  DateTime.Now,
            UserAgent =  HttpContext.Request.Headers["User-Agent"]! 
        };
        
        _logRepository.AddLog(newlog);
        
        if (newlog.isBlocked)
        {
            return Ok("Your Country is blocked");
        }
        return Ok(" logged");

    }
}