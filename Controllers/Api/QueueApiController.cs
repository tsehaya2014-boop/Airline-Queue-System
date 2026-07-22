using AirlineQueueSystem.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace AirlineQueueSystem.Web.Controllers.Api{

[ApiController]
[Route("api/queue")]
public class QueueApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public QueueApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]

    public IActionResult GetQueue()
    {
        var queue = _context.QueueTickets
        .Where(q => q.Status !="Completed")
        .OrderBy(q => q.ServiceType)
        .ThenBy(q=> q.QueuePosition)
        .ToList();

        return Ok(queue);
    }
}}