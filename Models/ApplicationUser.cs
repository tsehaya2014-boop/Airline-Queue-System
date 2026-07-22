// Imports the identity framework for user authentication and authorization.
using Microsoft.AspNetCore.Identity;

//places the class inthe models namespace.
namespace AirlineQueueSystem.Web.Models
{
    //Creates our own user class that inherits from the IdentityUser class. This allows us to add our own properties to the user class.
    public class ApplicationUser : IdentityUser
    {
        public string FullName {get;set;} = string.Empty;

    public string EmployeeId {get;set;} = string.Empty;
    };
}