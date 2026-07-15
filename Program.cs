using AirlineQueueSystem.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using AirlineQueueSystem.Web.Models;


//Creates the application builder. It loads configuration, services and environment settings.
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Adds MVC support. It enables contollers,views, model binding and validation.
builder.Services.AddControllersWithViews();

//This connects us to our Database.
//builder.services - built-in dependency injection container that allows us to register and resolve services. It manages the lifetime of services and their dependencies.
//Add db context- registers our database
//options - represents db configuration.
//UseSSqlServer - Tells EF CORE to use SQL Server configuration
// builder.Configuration- read values from applsetting.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer (
    builder.Configuration.GetConnectionString("DefaultConnection")
)
);

// Configuring Identity option requirments and adding authentication system.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => 
{
options.Password.RequireNonAlphanumeric = false;
options.Password.RequireUppercase = true;
options.Password.RequireLowercase = true;
options.Password.RequireDigit = true;
options.Password.RequiredLength = 6;

})

//store users and roles in the database using EF core. This allows us to manage users and roles in the database.
.AddEntityFrameworkStores<ApplicationDbContext>()
//Adds support for password reset tokens, two factor authentication tokens, email confirmation tokens.
.AddDefaultTokenProviders();

//Cookie authentication
builder.Services.ConfigureApplicationCookie(options=>
{
    options.LoginPath = "/Account/login";
    options.AccessDeniedPath = "/Account/AccessDenied";
 });
//Creates the actual application.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting(); //Enables route matching
app.UseAuthentication(); //Checks who the user is

app.UseAuthorization(); //checks what the user can access.

app.MapStaticAssets();

//Gives us the default url /home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
