using ApiSiteStore.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiSiteStore.Mvc.Controllers;

public class HomeController(ApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(string? q, CancellationToken cancellationToken)
    {
        ViewBag.Query = q;
        var products = await apiClient.GetProductsAsync(q, cancellationToken);
        return View(products);
    }
}
