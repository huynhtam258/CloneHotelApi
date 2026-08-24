using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelListing.API.Application.DTOs.Country;

public class UpdateCountryDto: CreateCountryDto
{
    [Required]
    public int Id { get; set; }
}
