using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Models.DTOs;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication;

namespace AirlineQueueSystem.Web.Controllers.Api;
[ApiController]
[Route("api/passenger")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,Roles ="Passenger")]
public class PassengerApiController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IQueueService _queueService;

    public PassengerApiController(
        UserManager<ApplicationUser> userManager,
        IQueueService queueService)
    {
        _userManager = userManager;
        _queueService = queueService;
    }

[HttpGet("ticket")]
public async Task<IActionResult> GetMyTicket()
    {
        var passenger = await _userManager.GetUserAsync(User);
        if(passenger == null)
return Unauthorized();

var ticket = _queueService.GetActiveTicket(passenger.Id);

if(ticket == null)
return NotFound();

return Ok(new TicketDto {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            ServiceType = ticket.ServiceType,
            Status = ticket.Status,
            QueuePosition = ticket.QueuePosition,
            CreatedAt = ticket.CreatedAt
});
    }

[HttpGet("history")]
public async Task<IActionResult> History()
    {
        var passenger = await _userManager.GetUserAsync(User);
        if(passenger == null)
            return Unauthorized();

        var history = _queueService.GetHistory(passenger.Id);
        return Ok(history);

    }
    };