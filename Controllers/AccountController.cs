using AirlineQueueSystem.Web.Models;
using AirlineQueueSystem.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AirlineQueueSystem.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager
    )
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }


    [HttpGet]
    public IActionResult Register()
    {

        return View();
    }


    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if(ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user !=null)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    false

                );

                if(result.Succeeded) {
                     if (await _userManager.IsInRoleAsync(user, "Admin"))
    {
        return RedirectToAction("Users", "Admin");
    }
                if (await _userManager.IsInRoleAsync(user, "Passenger"))
                 {
                    return RedirectToAction("Dashboard", "Passenger");
                    }

                    if (await _userManager.IsInRoleAsync(user, "Staff"))
                            {
                        return RedirectToAction("Dashboard", "Staff");
                                }
                }
            }
        ModelState.AddModelError("", "Invalid email or password");
        }
        if (!ModelState.IsValid)
    return BadRequest(ModelState);
        return View(model);
    }


    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if(ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if(result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user,"Passenger");
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Dashboard", "Passenger");
            }

            foreach(var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }
if (!ModelState.IsValid)
    return BadRequest(ModelState);
        return View(model);
    }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Logout()
{
    if (!ModelState.IsValid)
    return BadRequest(ModelState);
    await _signInManager.SignOutAsync();

    return RedirectToAction("Index", "Home");
}
    
}


