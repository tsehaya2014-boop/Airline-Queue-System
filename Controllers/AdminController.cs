using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AirlineQueueSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineQueueSystem.Web.Controllers;


[Authorize(Roles = "Admin")]
public class AdminController : Controller
{

    private readonly UserManager<ApplicationUser> _userManager;


    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }



    // User search page
    public async Task<IActionResult> Users(string search)
    {

        var users = _userManager.Users.AsQueryable();


        if(!string.IsNullOrEmpty(search))
        {
            users = users.Where(u =>
                u.Email.Contains(search) ||
                u.UserName.Contains(search)
            );
        }


        return View(await users.ToListAsync());

    }



    // User profile page

    public async Task<IActionResult> UserDetails(string id)
    {

        if(id == null)
        {
            return NotFound();
        }


        var user = await _userManager.FindByIdAsync(id);


        if(user == null)
        {
            return NotFound();
        }


        return View(user);

    }




    // Assign Staff role

    [HttpPost]
    public async Task<IActionResult> MakeStaff(string id)
    {

        var user = await _userManager.FindByIdAsync(id);


        if(user == null)
        {
            return NotFound();
        }



        if(!await _userManager.IsInRoleAsync(user,"Staff"))
        {
            await _userManager.AddToRoleAsync(user,"Staff");
        }


        return RedirectToAction(nameof(UserDetails), new {id});

    }
    [HttpPost]
public async Task<IActionResult> RemoveStaff(string id)
{
    var user = await _userManager.FindByIdAsync(id);

    if(user == null)
    {
        return NotFound();
    }


    if(await _userManager.IsInRoleAsync(user,"Staff"))
    {
        await _userManager.RemoveFromRoleAsync(user,"Staff");
    }


    return RedirectToAction("UserDetails", new { id=id });
}


}