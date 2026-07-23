namespace AirlineQueueSystem.Web.Models.DTOs;

public class QueueStatisticsDto 
{
    public int Waiting {get; set;}
    public int Serving {get; set;}
    public int Completed {get; set;}
    public int TotalToday {get; set;}
}