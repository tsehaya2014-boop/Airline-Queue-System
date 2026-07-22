using Microsoft.AspNetCore.Identity;
using AirlineQueueSystem.Web.Models;

namespace AirlineQueueSystem.Web.Data;

public static class UserSeeder
{
    public static async Task SeedUsersAsync(
        UserManager<ApplicationUser> userManager)
    {
        var staffEmail = "staff@airport.com";

        var staff =
            await userManager.FindByEmailAsync(staffEmail);


        if(staff != null)
        {
            await userManager.AddToRoleAsync(
                staff,
                "Staff"
            );
        }
    }
}