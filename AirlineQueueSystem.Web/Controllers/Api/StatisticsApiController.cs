using AirlineQueueSystem.Web.Data;
using AirlineQueueSystem.Web.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AirlineQueueSystem.Web.Controllers.Api;
[ApiController]
[Route("api/statistics")]

public class StatisticsApiController :ControllerBase
{
    private readonly ApplicationDbContext _context;
    public StatisticsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetStatistics()
    {
        var dto = new QueueStatisticsDto
        {
            Waiting = _context.QueueTickets.Count(x => x.Status == "Waiting"),
            Serving = _context.QueueTickets.Count(x => x.Status == "Serving"),
            Completed = _context.QueueTickets.Count(x => x.Status == "Completed"),
            TotalToday = _context.QueueTickets.Count(x => x.CreatedAt.Date == DateTime.Today)
        };
        return Ok(dto);
    }
}