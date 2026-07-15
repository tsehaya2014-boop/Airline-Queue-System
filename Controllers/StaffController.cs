using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AirlineQueueSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualBasic;

[Authorize(Roles= "Staff")]
public class StaffController : Controller {

private readonly ApplicationDbContext _context;

public StaffController(ApplicationDbContext context)
    {
        _context = context;

    }
public async Task<IActionResult> Dashboard()
    {
        var model = new StaffDashboardViewModel {
        CheckInTickets = _context.QueueTickets
        .Where(x=>x.ServiceType == "Check-In" && x.Status != "Completed")
                .OrderBy(x => x.QueuePosition)
                .ToList(),
            
            BaggageTickets = _context.QueueTickets
            .Where(x=>x.ServiceType == "Baggage" && x.Status != "Completed")
            .OrderBy(x=> x.QueuePosition)
            .ToList(),

            BookingTickets = _context.QueueTickets
            .Where(x=> x.ServiceType == "Ticket Booking" && x.Status !="Completed")
            .OrderBy(x=>x.QueuePosition)
            .ToList(),

            CustomerSupportTickets = _context.QueueTickets
            .Where(x => x.ServiceType == "Customer Support"
                     && x.Status != "Completed")
            .OrderBy(x => x.QueuePosition)
            .ToList()
        };
return View(model);
}

public void RecalculateQueue(string Service) {
        var WaitingTickets = _context.QueueTickets
        .Where(t=>t.ServiceType == Service && t.Status == "Waiting")
        .OrderBy(t => t.CreatedAt).ToList();

int position = 1;
        foreach (var ticket in WaitingTickets) {
            ticket.QueuePosition = position;
            position++;
        }
        _context.SaveChanges();
    }

[HttpPost]
public IActionResult CallNext(string service)
{
    // Make sure only one ticket is being served for this service
    var servingTicket = _context.QueueTickets
        .FirstOrDefault(t =>
            t.ServiceType == service &&
            t.Status == "Serving");

    if (servingTicket != null)
    {
        return RedirectToAction(nameof(Dashboard));
    }

    // Get the next waiting passenger
    var nextTicket = _context.QueueTickets
        .Where(t =>
            t.ServiceType == service &&
            t.Status == "Waiting")
        .OrderBy(t => t.QueuePosition)
        .FirstOrDefault();

    if (nextTicket == null)
    {
        return RedirectToAction(nameof(Dashboard));
    }

    nextTicket.Status = "Serving";

    _context.SaveChanges();

    return RedirectToAction(nameof(Dashboard));
}

    [HttpPost]
    public IActionResult CompleteTicket(int Id)
    {
        var ticket = _context.QueueTickets.FirstOrDefault(t=>t.Id == Id);
        if(ticket == null)
        {
            return NotFound();
        }
        ticket.Status = "Completed";
        _context.SaveChanges();
        RecalculateQueue(ticket.ServiceType);
        return RedirectToAction(nameof(Dashboard));
    }
}