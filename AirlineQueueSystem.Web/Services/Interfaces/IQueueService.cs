using AirlineQueueSystem.Web.Models;

namespace AirlineQueueSystem.Web.Services.Interfaces;

public interface IQueueService
{
    Task<QueueTicket> GenerateTicketAsync(ApplicationUser passenger, string service);

    QueueTicket? GetActiveTicket(string passengerId);

    List<QueueTicket> GetHistory(string passengerId);
}