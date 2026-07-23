using AirlineQueueSystem.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AirlineQueueSystem.Web.Data;

//Creates our Database Context that inherits from IdentityDbContext. (Manager of the entire database)
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{

//This is the constructor for our ApplicationDbContext class. It takes in DbContextOptions and passes them to the base class constructor
public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
:base(options)
{
}

//Creates table for ServiceType and QueueTicket in our database. The null! operator is used to suppress the compiler warning for uninitialized non-nullable properties.
public DbSet<ServiceType> ServiceTypes {get; set;} = null!;
public DbSet<QueueTicket> QueueTickets {get; set;} = null!;

//Configures relationships, contraints, table names, seed data, and indexes. It is called when the model is being built. And configuring things in EF helps us from not directly updating the db.
protected override void OnModelCreating(ModelBuilder modelBuilder) 
{
    //Required since we are inhertiing from IdentityDb context and it configures all the tables.     
base.OnModelCreating(modelBuilder);
modelBuilder.Entity<ServiceType>().HasData(
    new ServiceType { Id = 1, Name = "Check-in" },
    new ServiceType { Id = 2, Name = "Customer Support" },
    new ServiceType { Id = 3, Name = "Ticket" },
    new ServiceType { Id = 4, Name = "Baggage Claim"}
);

} }