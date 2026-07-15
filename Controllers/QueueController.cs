using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AirlineQueueSystem.Web.Controllers;

[Authorize]
public class QueueController : Controller
{
        private readonly ApplicationDbContext _context;
        private readonly  UserManager<ApplicationUser> _userManager;
        public QueueController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IActionResult SelectService()
    {
        return View();
    }
        [HttpPost]
public async Task<IActionResult> GenerateTicket(string service)
{
    var passenger = await _userManager.GetUserAsync(User);

    if (passenger == null)
    {
        return Challenge();
    }


    // Check if passenger already has an active ticket

    var existingTicket = await _context.QueueTickets
        .FirstOrDefaultAsync(q =>
            q.PassengerId == passenger.Id &&
            (q.Status == "Waiting" || q.Status == "Serving"));


    if (existingTicket != null)
    {
        return RedirectToAction(
            "Ticket",
            new { id = existingTicket.Id }
        );
    }



    // Generate new ticket only if no active ticket exists

    var ticket = new QueueTicket
    {
        PassengerId = passenger.Id,

        ServiceType = service,

        Status = "Waiting",

        CreatedAt = DateTime.Now
    };


    // Generate ticket number

    var count = await _context.QueueTickets.CountAsync();

    string prefix = service switch
{
    "Check-In" => "C",
    "Baggage" => "B",
    "Ticket Booking" => "T",
    "Customer Support" => "S",
    _ => "Q"
};


var lastTicketNumber = await _context.QueueTickets
    .Where(q => q.ServiceType == service)
    .CountAsync();


ticket.TicketNumber = prefix + (lastTicketNumber + 1).ToString("000");
ticket.QueuePosition = await _context.QueueTickets
    .CountAsync(q =>
        q.ServiceType == service &&
        q.Status == "Waiting") + 1;


    _context.QueueTickets.Add(ticket);

    await _context.SaveChangesAsync();


    return RedirectToAction(
        "Ticket",
        new { id = ticket.Id }
    );
}
        public IActionResult Ticket(int id)
{
    var ticket = _context.QueueTickets
        .FirstOrDefault(q => q.Id == id);

    if (ticket == null)
    {
        return NotFound();
    }

    return View(ticket);
}

        public async Task<IActionResult> MyTicket()
{
    var passenger = await _userManager.GetUserAsync(User);

    if (passenger == null)
    {
        return Challenge();
    }

    var ticket = _context.QueueTickets
        .Where(q => q.PassengerId == passenger.Id)
        .OrderByDescending(q => q.CreatedAt)
        .FirstOrDefault();

    return View(ticket);
}
}