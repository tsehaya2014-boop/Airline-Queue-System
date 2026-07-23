using AirlineQueueSystem.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.Hubs;
using AirlineQueueSystem.Web.Services;
using AirlineQueueSystem.Web.Services.Interfaces;
using AirlineQueueSystem.Web.Mapping;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AirlineQueueSystem.Web.MiddleWare;

//Creates the application builder. It loads configuration, services and environment settings.
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Adds MVC support. It enables contollers,views, model binding and validation.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IQueueService, QueueService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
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
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"]!)
        )
    };
});
//Cookie authentication
builder.Services.ConfigureApplicationCookie(options=>
{
    options.LoginPath = "/Account/login";
    options.AccessDeniedPath = "/Account/AccessDenied";
 });
//Creates the actual application.
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = 
    scope. ServiceProvider
    .GetRequiredService<RoleManager<IdentityRole>>();

    await RoleSeeder.SeedRoleAsync(roleManager);
    var userManager =
scope.ServiceProvider
.GetRequiredService<UserManager<ApplicationUser>>();

await UserSeeder.SeedUsersAsync(userManager);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
} else
{
    
    app.UseSwagger();

app.UseSwaggerUI(c=>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json","AirlineQueueSystem API v1" );
});
}
app.UseMiddleware<ExceptionHandlingMiddleware>();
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
app.MapHub<QueueHub>("/queueHub");


app.Run();
