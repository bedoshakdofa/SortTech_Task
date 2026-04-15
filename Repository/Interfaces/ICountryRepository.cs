using Task_Sortech.Helper;
using Task_Sortech.Models;

namespace Task_Sortech.Repository.Interfaces;

public interface ICountryRepository
{
    bool AddCountry(Country country);


    bool DeleteCountry(string countryCode);


    PaginatedList<Country> GetAll(Params param);


    bool IsCountryExist(string CountryCode);

    void RemoveTempExpCountry();

}