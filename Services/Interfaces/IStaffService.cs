using AirlineQueueSystem.Web.Models;

namespace AirlineQueueSystem.Web.Services.Interfaces;

public interface IStaffService
{
    IEnumerable<QueueTicket> GetWaitingTickets();
    QueueTicket? CallNextTicket();
    bool CompleteTicket(int ticketId);
    bool CancelTicket(int ticketId);
}