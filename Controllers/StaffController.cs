using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.ViewModels;
using AirlineQueueSystem.Web.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Staff")]
public class StaffController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<QueueHub> _hub;


    public StaffController(
        ApplicationDbContext context,
        IHubContext<QueueHub> hub)
    {
        _context = context;
        _hub = hub;
    }



    // Staff Dashboard
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var model = new StaffDashboardViewModel
        {
            CheckInTickets = await _context.QueueTickets
                .Where(x => x.ServiceType == "Check-In"
                         && x.Status != "Completed")
                .OrderBy(x => x.QueuePosition)
                .ToListAsync(),


            BaggageTickets = await _context.QueueTickets
                .Where(x => x.ServiceType == "Baggage"
                         && x.Status != "Completed")
                .OrderBy(x => x.QueuePosition)
                .ToListAsync(),


            BookingTickets = await _context.QueueTickets
                .Where(x => x.ServiceType == "Ticket Booking"
                         && x.Status != "Completed")
                .OrderBy(x => x.QueuePosition)
                .ToListAsync(),


            CustomerSupportTickets = await _context.QueueTickets
                .Where(x => x.ServiceType == "Customer Support"
                         && x.Status != "Completed")
                .OrderBy(x => x.QueuePosition)
                .ToListAsync()
        };


        return View(model);
    }





    // Update queue positions
    private async Task RecalculateQueue(string service)
    {
        var waitingTickets = await _context.QueueTickets
            .Where(t =>
                t.ServiceType == service &&
                t.Status == "Waiting")
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();


        int position = 1;


        foreach(var ticket in waitingTickets)
        {
            ticket.QueuePosition = position;
            position++;
        }


        await _context.SaveChangesAsync();
    }






    // Call next passenger
    [HttpPost]
    public async Task<IActionResult> CallNext(string service)
    {
        // Check if someone is already being served
        var servingTicket = await _context.QueueTickets
            .FirstOrDefaultAsync(t =>
                t.ServiceType == service &&
                t.Status == "Serving");


        if(servingTicket != null)
        {
            return RedirectToAction(nameof(Dashboard));
        }



        // Get next waiting ticket
        var nextTicket = await _context.QueueTickets
            .Where(t =>
                t.ServiceType == service &&
                t.Status == "Waiting")
            .OrderBy(t => t.QueuePosition)
            .FirstOrDefaultAsync();



        if(nextTicket == null)
        {
            return RedirectToAction(nameof(Dashboard));
        }



        nextTicket.Status = "Serving";


        await _context.SaveChangesAsync();


        // Notify passengers instantly
        await _hub.Clients.All.SendAsync("QueueUpdated");


        return RedirectToAction(nameof(Dashboard));
    }







    // Complete current ticket
    [HttpPost]
    public async Task<IActionResult> CompleteTicket(int id)
    {
        var ticket = await _context.QueueTickets
            .FirstOrDefaultAsync(t => t.Id == id);



        if(ticket == null)
        {
            return NotFound();
        }



        ticket.Status = "Completed";


        await _context.SaveChangesAsync();



        await RecalculateQueue(ticket.ServiceType);



        await _hub.Clients.All.SendAsync("QueueUpdated");



        return RedirectToAction(nameof(Dashboard));
    }
}