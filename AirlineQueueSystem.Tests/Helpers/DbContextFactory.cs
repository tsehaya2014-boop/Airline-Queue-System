using AirlineQueueSystem.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace AirlineQueueSystem.Tests.Helpers;

public static class DbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;


        return new ApplicationDbContext(options);
    }
}