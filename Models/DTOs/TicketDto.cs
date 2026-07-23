namespace AirlineQueueSystem.Web.Models.DTOs;

public class TicketDto
{
    public int Id {get; set;}
    public string TicketNumber { get; set; } = string.Empty;

    public string ServiceType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int QueuePosition { get; set; }

    public DateTime CreatedAt { get; set; }
}