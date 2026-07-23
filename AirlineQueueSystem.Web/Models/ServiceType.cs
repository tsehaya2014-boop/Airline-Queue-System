//This model file stores Airline Serivces: like check-in, Baggage, Customer Support..

namespace AirlineQueueSystem.Web.Models;
public class ServiceType
{
    public int Id { get; set; }
    public string Name {get; set;} = string.Empty;
}