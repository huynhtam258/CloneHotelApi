using HotelListing.API.Application.DTOs.Country;
using HotelListing.API.Common.Models.Filtering;
using HotelListing.API.Common.Models.Paging;
using HotelListing.API.Common.Results;
using Microsoft.AspNetCore.JsonPatch;

namespace HotelListing.API.Application.Contracts;

public interface ICountriesService
{
    //Task<bool> CountryExistsAsync(int id);
    //Task<bool> CountryExistsAsync(string name);
    //Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto createDto);
    //Task<Result> DeleteCountryAsync(int id);
    Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync(CountryFilterParameters filters);
    //Task<Result<GetCountryHotelsDto>> GetCountryHotelsAsync(int id, PaginationParameters paginationParameters);
    //Task<Result<GetCountryHotelsDto>> GetCountryAsync(int id);
    //Task<Result> UpdateCountryAsync(int id, UpdateCountryDto updateDto);
    //Task<Result> PatchCountryAsync(int id, JsonPatchDocument<UpdateCountryDto> updateDto);
}
