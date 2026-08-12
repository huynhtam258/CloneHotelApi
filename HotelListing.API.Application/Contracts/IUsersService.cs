using HotelListing.API.Application.DTOs.Auth;
using HotelListing.API.Common.Results;

namespace HotelListing.API.Application.Contracts;

public interface IUsersService
{
    string UserId { get; }
    Task<Result<string>> LoginAsync(LoginUserDto dto);
    Task<Result<RegisteredUserDto>> RegisterAsync(RegisterUserDto dto);
}
