using Microsoft.AspNetCore.Mvc;
using Task_Sortech.Models;
using Task_Sortech.Repository.Interfaces;

namespace Task_Sortech.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryRepository _countries;
        private readonly CountryCodeServices _countryCodes;
        private readonly string? APIkey;

        public CountriesController(ICountryRepository Countries, CountryCodeServices CountryCodes)
        {
            _countries = Countries;
            _countryCodes = CountryCodes;
        }

        [HttpPost("block")]
        public ActionResult Block_country([FromBody] CountryRequest country)
        {
            
            var result=_countries.AddCountry(new Country
            {
                CountryCode = country.CountryCode,
                CountryName = _countryCodes.FindByCode(country.CountryCode),
            });
            if (!result)
                return StatusCode(409, "already exists");
            return Ok("added successfully");
        }

        [HttpDelete("block/{countryCode}")]

        public ActionResult Remove_country(string countryCode)
        {
            var result=_countries.DeleteCountry(countryCode);
            if (!result)
                return NotFound();
            
            return Ok("removed successfully");
        }

        [HttpGet("blocked")]

        public ActionResult<IEnumerable<Country>>Block_country([FromQuery] Params param)
        {
            var data=_countries.GetAll(param);
            return Ok(new
            {
                PageIndex=data.CurrantPage,
                PageSize=data.PageSize,
                totalCount=data.TotalCount,
                TotalPages=data.TotalPages,
                Data=data
            });
        }

        [HttpPost("temporal-block")]

        public ActionResult Block_temporal_country([FromBody] CountryTempRequest countryTemp)
        {
            if(!_countryCodes.AllCountryCodes.ContainsKey(countryTemp.CountryCode))
                return BadRequest("invalid country code");
            
            
            if (!(countryTemp.Dauration>1&&countryTemp.Dauration<1440))
                return BadRequest("invalid dauration");
            
            
            
            var result = _countries.AddCountry(new Country
            {
                CountryCode = countryTemp.CountryCode,
                CountryName = _countryCodes.FindByCode(countryTemp.CountryCode),
                Istemp = true,
                Dauration = DateTime.Now.AddMinutes(countryTemp.Dauration)
            });
            if (!result)
                return StatusCode(409, "already exists");
            return Ok("added successfully");
        }
    }
}