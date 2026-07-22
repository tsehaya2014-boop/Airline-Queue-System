using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AirlineQueueSystem.Web.Services
{
public class StaffService : IStaffService
{
    private readonly ApplicationDbContext _context;
    public StaffService(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<QueueTicket> GetWaitingTickets(){
        return _context.QueueTickets
        .Where(q=>q.Status == "Waiting")
        .OrderBy(q=>q.QueuePosition)
        .ToList();
    }

    public QueueTicket? CallNextTicket()
    {
        var ticket = _context.QueueTickets
        .Where(q=>q.Status =="Waiting")
        .OrderBy(q=> q.QueuePosition)
        .FirstOrDefault();

        if(ticket == null)
        return null;

        ticket.Status = "Serving";
        _context.SaveChanges();
        return ticket;
    }

    public bool CompleteTicket(int ticketId) {

    var ticket =_context.QueueTickets
    .FirstOrDefault(q=>q.Id == ticketId);

    if(ticket == null)
      return false;

      ticket.Status = "Completed";

      _context.SaveChanges();

      return true;
    }

    public bool CancelTicket(int ticketId)
    {
        var ticket = _context.QueueTickets.FirstOrDefault(q=>q.Id == ticketId);
        if(ticket == null)
        return false;

        ticket.Status="Cancelled";

        _context.SaveChanges();
        return true;
    }
}
}