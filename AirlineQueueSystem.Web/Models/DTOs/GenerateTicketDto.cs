using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace AirlineQueueSystem.Web.Models.DTOs;

public class GenerateTicketDto
{
    [Required]
    [StringLength(50)]
        public required string Service { get; set; }
}