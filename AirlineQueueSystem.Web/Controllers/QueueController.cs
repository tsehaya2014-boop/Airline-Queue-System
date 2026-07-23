using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AirlineQueueSystem.Web.Controllers;

[Authorize]
public class QueueController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IQueueService _queueService;

    public QueueController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IQueueService queueService)
    {
        _context = context;
        _userManager = userManager;
        _queueService = queueService;
    }


    // Display service selection page
    [HttpGet]
    public IActionResult SelectService()
    {
        return View();
    }


    // Generate passenger ticket
    [HttpPost]
    public async Task<IActionResult> GenerateTicket(string service)
    {
        var passenger = await _userManager.GetUserAsync(User);

        if (passenger == null)
        {
            return Challenge();
        }


        // Check existing active ticket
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


        // Generate new ticket using service
        var ticket = await _queueService.GenerateTicketAsync(
            passenger,
            service
        );


        return RedirectToAction(
            "Ticket",
            new { id = ticket.Id }
        );
    }



    // Display generated ticket
    [HttpGet]
    public async Task<IActionResult> Ticket(int id)
    {
        var ticket = await _context.QueueTickets
            .FirstOrDefaultAsync(q => q.Id == id);


        if (ticket == null)
        {
            return NotFound();
        }


        return View(ticket);
    }



    // Display passenger current ticket
    [HttpGet]
    public async Task<IActionResult> MyTicket()
    {
        var passenger = await _userManager.GetUserAsync(User);


        if (passenger == null)
        {
            return Challenge();
        }


        var ticket = await _context.QueueTickets
            .Where(q => q.PassengerId == passenger.Id)
            .OrderByDescending(q => q.CreatedAt)
            .FirstOrDefaultAsync();


        return View(ticket);
    } 
    [HttpPost]
public async Task<IActionResult> CancelTicket(int id)
{

    var ticket = await _context.QueueTickets
        .FirstOrDefaultAsync(x => x.Id == id);


    if(ticket == null)
    {
        return NotFound();
    }


    if(ticket.Status == "Waiting")
    {
        _context.QueueTickets.Remove(ticket);

        await _context.SaveChangesAsync();
    }


    return RedirectToAction("Dashboard");

}
}