using Asp.Versioning;
using HotelListing.API.Application.Contracts;
using HotelListing.API.Application.DTOs.Country;
using HotelListing.API.Common.Constants;
using HotelListing.API.Common.Models.Filtering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HotelListing.API.Controllers;

[Route("api/[controller]")]
[ApiController]
//[ApiVersion("1.0")]
//[EnableRateLimiting(RateLimitingConstants.FixedPolicy)]

public class CountriesController(ICountriesService countriesService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCountriesDto>>> GetCountries(
        [FromQuery] CountryFilterParameters? filters)
    {
        var result = await countriesService.GetCountriesAsync(filters);
        return ToActionResult(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetCountryDto>> GetCountry(int id)
    {
        var result = await countriesService.GetCountryAsync(id);
        return ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrator)]
    public async Task<ActionResult<GetCountriesDto>> PostCountry(CreateCountryDto createDto) {
        var result = await countriesService.CreateCountryAsync(createDto);

        if (!result.IsSuccess) return MapErrorsToResponse(result.Errors);

        return CreatedAtAction(nameof(GetCountry), new { id = result.Value!.Id }, result.Value);
    }
}
