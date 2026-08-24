using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.API.Application.Contracts;
using HotelListing.API.Application.DTOs.Country;
using HotelListing.API.Common.Constants;
using HotelListing.API.Common.Models.Filtering;
using HotelListing.API.Common.Models.Paging;
using HotelListing.API.Common.Results;
using HotelListing.API.Domain;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;


namespace HotelListing.API.Application.Services;

public class CountriesService(HotelListingDbContext context, IMapper mapper): ICountriesService
{
    public async Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync(CountryFilterParameters? filters)
    {
        var query = context.Countries.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters?.Search))
        {
            var term = filters.Search.Trim();
            query = query.Where(c => EF.Functions.Like(c.Name, $"%{term}")
            || EF.Functions.Like(c.ShortName, $"{term}"));
        }

        var countries = await query
            .AsNoTracking()
            .ProjectTo<GetCountriesDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        return Result<IEnumerable<GetCountriesDto>>.Success(countries);
    }

    public async Task<Result<GetCountryDto>> GetCountryAsync(int id)
    {
        var country = await context.Countries
            .AsNoTracking()
            .Where(q => q.CountryId == id)
            .ProjectTo<GetCountryDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return country is null
            ? Result<GetCountryDto>.Failure(new Error(ErrorCodes.NotFound, $"Country '{id}' was not found."))
            : Result<GetCountryDto>.Success(country);
    }

    public async Task<bool> CountryExistsAsync(int id)
    {
        return await context.Countries
            .AsNoTracking()
            .AnyAsync(e => e.CountryId == id);
    }

    public async Task<bool> CountryExistsAsync(string name)
    {
        return await context.Countries
            .AsNoTracking()
            .AnyAsync(e => e.Name == name);
    }

    //Task<Result<GetCountryDto>> ICountriesService.CreateCountryAsync(CreateCountryDto createDto)
    //{
    //    throw new NotImplementedException();
    //}

    //Task<Result> ICountriesService.DeleteCountryAsync(int id)
    //{
    //    throw new NotImplementedException();
    //}

    //Task<Result<IEnumerable<GetCountriesDto>>> ICountriesService.GetCountriesAsync(CountryFilterParameters filters)
    //{
    //    throw new NotImplementedException();
    //}

    //Task<Result<GetCountryHotelsDto>> ICountriesService.GetCountryAsync(int id)
    //{
    //    throw new NotImplementedException();
    //}

    //Task<Result<GetCountryHotelsDto>> ICountriesService.GetCountryHotelsAsync(int id, PaginationParameters paginationParameters)
    //{
    //    throw new NotImplementedException();
    //}

    //Task<Result> ICountriesService.PatchCountryAsync(int id, JsonPatchDocument<UpdateCountryDto> updateDto)
    //{
    //    throw new NotImplementedException();
    //}

    //Task<Result> ICountriesService.UpdateCountryAsync(int id, UpdateCountryDto updateDto)
    //{
    //    throw new NotImplementedException();
    //}
}
