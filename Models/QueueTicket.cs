using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AirlineQueueSystem.Web.Models;
public class QueueTicket
{
    public int Id {get; set; } //primary key
    [Required]
    [StringLength(50)]
    public string TicketNumber {get; set;} = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string ServiceType {get; set;} = string.Empty;
    public DateTime CreatedAt {get; set;}
  
    [Required]
    [StringLength(20)]
    public string Status {get; set;} = "Waiting"; 

    public DateTime? ServedAt {get; set;} 
    [Range(1, 10000)]
    public int QueuePosition {get; set;}
    public int ServiceTypeId {get; set;} //foreign key for service type
[Required]
    public string PassengerId {get; set;} = string.Empty;

[ForeignKey(nameof(PassengerId))]
public ApplicationUser? Passenger {get; set;}
}