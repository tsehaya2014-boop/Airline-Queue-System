using AutoMapper;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Models.DTOs;

namespace AirlineQueueSystem.Web.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<QueueTicket, TicketDto>();
    }
}