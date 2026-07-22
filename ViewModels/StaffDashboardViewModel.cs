using AirlineQueueSystem.Web.Models;

namespace AirlineQueueSystem.Web.ViewModels;

public class StaffDashboardViewModel
{

    public List<QueueTicket> CheckInTickets {get; set;} = new();
     
     public List<QueueTicket> BaggageTickets {get; set;} = new();
     public List<QueueTicket> BookingTickets {get; set; } = new();
     public List<QueueTicket> CustomerSupportTickets {get; set;}  = new();
}
  