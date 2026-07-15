using AirlineQueueSystem.Web.Models;
using Microsoft.VisualBasic;
using AirlineQueueSystem.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AirlineQueueSystem.Web.ViewModels;

public class StaffDashboardViewModel
{

    public List<QueueTicket> CheckInTickets {get; set;} = new();
     
     public List<QueueTicket> BaggageTickets {get; set;} = new();
     public List<QueueTicket> BookingTickets {get; set; } = new();
     public List<QueueTicket> CustomerSupportTickets {get; set;}  = new();
}
  