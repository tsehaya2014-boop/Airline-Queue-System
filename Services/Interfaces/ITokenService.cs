using AirlineQueueSystem.Web.Models;

namespace AirlineQueueSystem.Web.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
}