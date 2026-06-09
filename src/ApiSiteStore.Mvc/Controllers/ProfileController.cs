using ApiSiteStore.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiSiteStore.Mvc.Controllers;

public class ProfileController(ApiClient apiClient) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var token = HttpContext.Session.GetString("token");
        if (string.IsNullOrWhiteSpace(token))
        {
            return RedirectToAction("Login", "Account");
        }

        var profile = await apiClient.GetProfileAsync(token, cancellationToken);
        if (profile is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        return View(profile);
    }
}
