using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Models.DTOs;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AirlineQueueSystem.Web.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public AuthApiController(
UserManager<ApplicationUser> userManager,
ITokenService tokenService)
{
    _userManager = userManager;
    _tokenService = tokenService;
}

[HttpPost("login")]
public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if(user == null)
        return Unauthorized();

        var result = await _userManager.CheckPasswordAsync(user,dto.Password);

        if(!result)
        return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);

        var token = _tokenService.GenerateToken(user,roles);
        return Ok(new {
             message = "AuthApiController reached",
            token
        });

    }
}