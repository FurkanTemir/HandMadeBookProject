using DenemeProjesiHandMade.Interfaces;
using DenemeProjesiHandMade.Models.UserViewModels;
using DenemeProjesiHandMade.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenemeProjesiHandMade.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _userService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IUserService userService, ILogger<AccountController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Register(UserRegisterViewModel model)
    {
        var (succes, error) = await _userService.RegisterUserAsync(model);

        if (succes)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(model);
    }
    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error, _) = await _userService.LoginUserAsync(model);

        if (success)
        {
            _logger.LogInformation("User logged in: {Email}", model.Email);
            return LocalRedirect(returnUrl ?? Url.Content("~/"));
        }

        _logger.LogWarning("Login failed for {Email}: {Error}", model.Email, error);
        ModelState.AddModelError("", error);
        return View(model);
    }

    private IActionResult LocalRedirect(string returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }
}