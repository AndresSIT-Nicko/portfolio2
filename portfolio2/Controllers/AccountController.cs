using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _config;
    public AccountController(IConfiguration config) => _config = config;

    public IActionResult Login(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string password, string? returnUrl)
    {
        var real = _config["EditorPassword"];
        if (!string.IsNullOrEmpty(real) && password == real)
        {
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "editor") }, "Cookies");
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Courses");
        }
        ModelState.AddModelError("", "Wrong password.");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Index", "Home");
    }
}