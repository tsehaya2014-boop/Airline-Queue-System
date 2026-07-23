using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace AirlineQueueSystem.Web.Controllers;

[Authorize(Roles ="Passenger")]
public class PassengerController : Controller
{
     private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PassengerController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
   public async Task<IActionResult> Dashboard()
{
    var passenger = await _userManager.GetUserAsync(User);

    if (passenger == null)
    {
        return Challenge();
    }

    var activeTicket = _context.QueueTickets
        .FirstOrDefault(q =>
            q.PassengerId == passenger.Id &&
            (q.Status == "Waiting" || q.Status == "Serving"));

    return View(activeTicket);
}
}