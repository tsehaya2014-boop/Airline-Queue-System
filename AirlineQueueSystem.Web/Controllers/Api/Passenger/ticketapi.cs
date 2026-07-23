using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Models.DTOs;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AirlineQueueSystem.Web.Controllers.Api;

[ApiController]
[Route("api/passenger")]
[Authorize]
public class TicketApiController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IQueueService _queueService;

    public TicketApiController(
        UserManager<ApplicationUser> userManager,
        IQueueService queueService)
    {
        _userManager = userManager;
        _queueService = queueService;
    }

    [HttpPost("ticket")]
    public async Task<IActionResult> GenerateTicket(GenerateTicketDto request)
    {
        var passenger = await _userManager.GetUserAsync(User);

        if (passenger == null)
        {
            return Unauthorized();
        }

        var ticket = await _queueService.GenerateTicketAsync(passenger, request.Service);

        return Ok(new
        {
            ticket.Id,
            ticket.TicketNumber,
            ticket.ServiceType,
            ticket.Status,
            ticket.QueuePosition
        });
    }
}