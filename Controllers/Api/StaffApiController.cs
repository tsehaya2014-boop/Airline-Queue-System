using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AirlineQueueSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
namespace AirlineQueueSystem.Web.Controllers.Api
{
    [ApiController]
    [Route("api/staff")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    Roles = "Staff")]
    public class StaffApiController : ControllerBase
    {
        private readonly IStaffService _staffService;

        public StaffApiController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        [HttpGet("waiting")]
        public IActionResult Waiting()
        {
            return Ok(_staffService.GetWaitingTickets());
        }

        [HttpPost("next")]
        public IActionResult Next()
        {
            var ticket = _staffService.CallNextTicket();

            if (ticket == null)
                return NotFound("No waiting tickets");

            return Ok(ticket);
        }

        [HttpPost("{id}/complete")]
        public IActionResult Complete(int id)
        {
            var result = _staffService.CompleteTicket(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPost("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            var result = _staffService.CancelTicket(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}