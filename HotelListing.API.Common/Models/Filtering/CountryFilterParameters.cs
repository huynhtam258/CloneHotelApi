namespace HotelListing.API.Common.Models.Filtering;

public class CountryFilterParameters : BaseFilterParameter
{
    public string? CountryName { get; set; }
    public bool? HasHotels { get; set; }
}
