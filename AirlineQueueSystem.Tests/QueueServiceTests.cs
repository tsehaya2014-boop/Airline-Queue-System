using AirlineQueueSystem.Tests.Helpers;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;


namespace AirlineQueueSystem.Tests;


public class QueueServiceTests
{

    private QueueService CreateService()
    {
        var context = DbContextFactory.Create();

        var logger = new Mock<ILogger<QueueService>>();

        return new QueueService(
            context,
            logger.Object
        );
    }



    [Fact]
    public async Task GenerateTicketAsync_ShouldCreateTicket()
    {
        // Arrange

        var service = CreateService();

        var passenger = new ApplicationUser
        {
            Id = "user1",
            FullName = "Test Passenger"
        };


        // Act

        var ticket = await service.GenerateTicketAsync(
            passenger,
            "Check-In"
        );


        // Assert

        Assert.NotNull(ticket);

        Assert.Equal("C001", ticket.TicketNumber);

        Assert.Equal("Waiting", ticket.Status);

        Assert.Equal(1, ticket.QueuePosition);
    }



    [Fact]
    public async Task GenerateTicketAsync_ShouldReturnExistingTicket()
    {
        // Arrange

        var service = CreateService();

        var passenger = new ApplicationUser
        {
            Id = "user1",
            FullName = "Passenger"
        };


        var firstTicket =
            await service.GenerateTicketAsync(
                passenger,
                "Check-In"
            );


        // Act

        var secondTicket =
            await service.GenerateTicketAsync(
                passenger,
                "Check-In"
            );


        // Assert

        Assert.Equal(
            firstTicket.Id,
            secondTicket.Id
        );
    }



    [Fact]
    public void GetActiveTicket_ShouldReturnActiveTicket()
    {

        var context = DbContextFactory.Create();

        context.QueueTickets.Add(
            new QueueTicket
            {
                TicketNumber = "C001",
                PassengerId = "user1",
                ServiceType = "Check-In",
                Status = "Waiting",
                QueuePosition = 1,
                CreatedAt = DateTime.Now
            }
        );


        context.SaveChanges();


        var logger =
            new Mock<ILogger<QueueService>>();


        var service =
            new QueueService(
                context,
                logger.Object
            );


        var result =
            service.GetActiveTicket("user1");


        Assert.NotNull(result);

        Assert.Equal(
            "C001",
            result!.TicketNumber
        );
    }



    [Fact]
    public void GetActiveTicket_ShouldReturnNull()
    {

        var service = CreateService();


        var result =
            service.GetActiveTicket("unknown");


        Assert.Null(result);
    }




    [Fact]
    public void GetHistory_ShouldReturnTickets()
    {

        var context = DbContextFactory.Create();


        context.QueueTickets.AddRange(

            new QueueTicket
            {
                TicketNumber="C001",
                PassengerId="user1",
                Status="Completed",
                ServiceType="Check-In",
                CreatedAt=DateTime.Now.AddDays(-1)
            },


            new QueueTicket
            {
                TicketNumber="C002",
                PassengerId="user1",
                Status="Completed",
                ServiceType="Check-In",
                CreatedAt=DateTime.Now
            }

        );


        context.SaveChanges();


        var logger =
            new Mock<ILogger<QueueService>>();


        var service =
            new QueueService(
                context,
                logger.Object
            );


        var history =
            service.GetHistory("user1");


        Assert.Equal(
            2,
            history.Count
        );


        Assert.Equal(
            "C002",
            history[0].TicketNumber
        );
    }

}