using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PersonalResearchAssistantV5.Models;

namespace PersonalResearchAssistantV5.Controllers;

public sealed class AccountController : Controller
{
    private const string DemoEmail = "demo@researchatlas.app";
    private const string DemoPassword = "ResearchDemo!";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToDashboard();
        }

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            Name = model.Name.Trim(),
            ContactNumber = model.ContactNumber.Trim(),
            UserType = AppRoles.User
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        TempData["Success"] = "Your account request was submitted. An administrator must approve it before you can sign in.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToDashboard();
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (string.Equals(model.Email.Trim(), DemoEmail, StringComparison.OrdinalIgnoreCase)
            && string.Equals(model.Password, DemoPassword, StringComparison.Ordinal))
        {
            return Redirect("/demo/?session=demo");
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "The email or password is incorrect.");
            return View(model);
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
        if (passwordResult.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Too many unsuccessful attempts. Try again in 10 minutes.");
            return View(model);
        }

        if (!passwordResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "The email or password is incorrect.");
            return View(model);
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Your account is waiting for administrator approval.");
            return View(model);
        }

        await _signInManager.SignInAsync(user, model.RememberMe);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return roles.Contains(AppRoles.Admin)
            ? RedirectToAction("AdminHome", "Home")
            : RedirectToAction("UserHome", "Home");
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToDashboard() => User.IsInRole(AppRoles.Admin)
        ? RedirectToAction("AdminHome", "Home")
        : RedirectToAction("UserHome", "Home");
}
