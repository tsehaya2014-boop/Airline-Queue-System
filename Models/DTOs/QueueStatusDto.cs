namespace AirlineQueueSystem.Web.Models.DTOs;

public class QueueStatusDto
{
    public string TicketNumber { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int QueuePosition { get; set; }

    public int EstimatedWait { get; set; }
}