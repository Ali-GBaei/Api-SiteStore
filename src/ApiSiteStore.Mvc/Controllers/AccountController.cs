using ApiSiteStore.Mvc.Models;
using ApiSiteStore.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiSiteStore.Mvc.Controllers;

public class AccountController(ApiClient apiClient) : Controller
{
    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await apiClient.LoginAsync(model, cancellationToken);
        if (result is null)
        {
            ModelState.AddModelError(string.Empty, "ورود ناموفق بود.");
            return View(model);
        }

        HttpContext.Session.SetString("token", result.Token);
        HttpContext.Session.SetString("fullName", result.FullName);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await apiClient.RegisterAsync(model, cancellationToken);
        if (result is null)
        {
            ModelState.AddModelError(string.Empty, "ثبت‌نام ناموفق بود.");
            return View(model);
        }

        HttpContext.Session.SetString("token", result.Token);
        HttpContext.Session.SetString("fullName", result.FullName);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
