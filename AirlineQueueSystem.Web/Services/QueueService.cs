using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Services.Interfaces;

namespace AirlineQueueSystem.Web.Services;

public class QueueService : IQueueService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<QueueService> _logger;

    public QueueService(ApplicationDbContext context, ILogger<QueueService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public QueueTicket? GetActiveTicket(string passengerId)
    {
        return _context.QueueTickets
            .FirstOrDefault(q =>
                q.PassengerId == passengerId &&
                (q.Status == "Waiting" || q.Status == "Serving"));
    }

    public List<QueueTicket> GetHistory(string passengerId)
    {
        return _context.QueueTickets
            .Where(q => q.PassengerId == passengerId)
            .OrderByDescending(q => q.CreatedAt)
            .ToList();
    }

    public async Task<QueueTicket> GenerateTicketAsync(ApplicationUser passenger, string service)
    {
        var existing = GetActiveTicket(passenger.Id);

        if (existing != null)
            return existing;

        string prefix = service switch
        {
            "Check-In" => "C",
            "Baggage" => "B",
            "Ticket Booking" => "T",
            "Customer Support" => "S",
            _ => "X"
        };

        var lastTicket = _context.QueueTickets
            .Where(x => x.ServiceType == service)
            .OrderByDescending(x => x.Id)
            .FirstOrDefault();

        int next = 1;

        if (lastTicket != null)
        {
            next = int.Parse(lastTicket.TicketNumber.Substring(1)) + 1;
        }
        string ticketNumber = $"{prefix}{next:D3}";

        int position = _context.QueueTickets
            .Count(x =>
                x.ServiceType == service &&
                x.Status == "Waiting") + 1;

        var ticket = new QueueTicket
        {
            TicketNumber = ticketNumber,
            PassengerId = passenger.Id,
            ServiceType = service,
            Status = "Waiting",
            QueuePosition = position,
            CreatedAt = DateTime.Now
        };

        _context.QueueTickets.Add(ticket);

        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Ticket {TicketNumber} generated for passenger {PassengerId} ({Service})",
           ticket.TicketNumber,
           passenger.Id,
           service
        );

        if(existing !=null)
        {
            _logger.LogWarning(
                "Passenger {PassengerId} attempted to generate another active ticket.",
                passenger.Id);

             return existing;
        }

        return ticket;
    }
}