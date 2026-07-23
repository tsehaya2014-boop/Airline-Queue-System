using AirlineQueueSystem.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace AirlineQueueSystem.Web.Controllers.Api;

[ApiController]
[Route("api/display")]
public class DisplayApiController : ControllerBase
{private readonly ApplicationDbContext  _context;

public DisplayApiController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpGet("Serving")]

    public IActionResult CurrentlyServing()
    {
        var tickets = _context.QueueTickets
        .Where(q=>q.Status == "Serving")
        .OrderBy(q=>q.ServiceType)
        .ToList();

        return Ok(tickets);
    }
    }