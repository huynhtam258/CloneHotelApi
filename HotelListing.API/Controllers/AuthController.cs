using HotelListing.API.Application.Contracts;
using HotelListing.API.Application.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController(IUsersService userService) : BaseApiController
{
    [HttpPost("register")]
    public async Task<ActionResult<RegisteredUserDto>> Register(RegisterUserDto registerUserDto)
    {
        var result = await userService.RegisterAsync(registerUserDto);
        return ToActionResult(result);
    }

    public async Task<ActionResult<string>> Login(LoginUserDto loginUserDto)
    {
        var result = await userService.LoginAsync(loginUserDto);
        return ToActionResult(result);
    }
}
