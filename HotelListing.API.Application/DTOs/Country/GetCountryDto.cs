using HotelListing.API.Application.DTOs.Hotels;
using HotelListing.API.Common.Models.Paging;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelListing.API.Application.DTOs.Country;

public class GetCountryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName {  get; set; } = string.Empty;
    //public List<GetHotelSlimDto> Hotels { get; set; } = new();
}

public class GetCountryHotelsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public PagedResult<GetCountryHotelsDto> Hotels { get; set; } = new();
}

public class GetCountriesDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty ;
    public string ShortName { get; set; }= string.Empty;
}