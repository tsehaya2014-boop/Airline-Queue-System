using Microsoft.AspNetCore.Identity;

namespace AirlineQueueSystem.Web.Data;

public static class RoleSeeder
{
    public static async Task SeedRoleAsync(
        RoleManager<IdentityRole> roleManager
    )
    {
        string[] roles =
        {
            "Admin",
            "Staff",
            "Passenger"
        };
        foreach(var role in roles)
        {
            if(!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role)
                );
            }
        }
    }
}