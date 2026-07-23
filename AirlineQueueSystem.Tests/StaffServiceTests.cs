using AirlineQueueSystem.Tests.Helpers;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;


namespace AirlineQueueSystem.Tests;


public class StaffServiceTests
{


    private StaffService CreateService()
{
    var context =
        DbContextFactory.Create();

    var logger =
        new Mock<ILogger<StaffService>>();

    return new StaffService(
        context,
        logger.Object
    );
}



    [Fact]
    public void CallNextTicket_ShouldChangeStatusToServing()
    {

        var context =
            DbContextFactory.Create();


        context.QueueTickets.Add(
            new QueueTicket
            {
                TicketNumber="C001",
                Status="Waiting",
                ServiceType="Check-In",
                QueuePosition=1,
                PassengerId="user1"
            }
        );


        context.SaveChanges();



        var logger = new Mock<ILogger<StaffService>>();

var service =
    new StaffService(
        context,
        logger.Object
    );



        var ticket =
            service.CallNextTicket();



        Assert.NotNull(ticket);

        Assert.Equal(
            "Serving",
            ticket!.Status
        );

    }





    [Fact]
    public void CompleteTicket_ShouldChangeStatus()
    {

        var context =
            DbContextFactory.Create();


        context.QueueTickets.Add(
            new QueueTicket
            {
                Id=1,
                TicketNumber="C001",
                Status="Serving",
                ServiceType="Check-In"
            }
        );


        context.SaveChanges();


        var logger = new Mock<ILogger<StaffService>>();

var service =
    new StaffService(
        context,
        logger.Object
    );



        var result =
            service.CompleteTicket(1);



        Assert.True(result);



        var ticket =
            context.QueueTickets.First();


        Assert.Equal(
            "Completed",
            ticket.Status
        );
    }





    [Fact]
    public void CancelTicket_ShouldChangeStatus()
    {

        var context =
            DbContextFactory.Create();


        context.QueueTickets.Add(
            new QueueTicket
            {
                Id=1,
                TicketNumber="C001",
                Status="Waiting",
                ServiceType="Check-In"
            }
        );


        context.SaveChanges();

var logger = new Mock<ILogger<StaffService>>();

var service =
    new StaffService(
        context,
        logger.Object
    );



        var result =
            service.CancelTicket(1);



        Assert.True(result);



        var ticket =
            context.QueueTickets.First();



        Assert.Equal(
            "Cancelled",
            ticket.Status
        );
    }

}