using AutoMapper;
using HotelListing.API.Domain;
using HotelListing.API.Application.DTOs.Country;

namespace HotelListing.API.Application.MappingProfiles;

public class CountryMappingProfile : Profile
{
    public CountryMappingProfile()
    {
        CreateMap<Country, GetCountriesDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.CountryId));
    }
}
