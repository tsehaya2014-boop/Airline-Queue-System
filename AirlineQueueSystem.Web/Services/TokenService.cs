using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AirlineQueueSystem.Web.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(ApplicationUser user, IList<string> roles)

    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!)
        };
        foreach(var role in roles)
        {
            claims.Add(
                new Claim(ClaimTypes.Role, role)
            );
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _configuration["JwtSettings:Key"]!));    

var credentials = new SigningCredentials(
    key, 
    SecurityAlgorithms.HmacSha256
    );

var token = new JwtSecurityToken(
    issuer:  _configuration["JwtSettings:Issuer"],
    audience: _configuration["JwtSettings:Audience"],
    claims:claims,
     expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:DurationInMinutes"])),
    signingCredentials: credentials
);

return new JwtSecurityTokenHandler().WriteToken(token);
}
}

