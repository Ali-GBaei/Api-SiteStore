using ApiSiteStore.Application.Contracts;
using ApiSiteStore.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSiteStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ProductDto>>> GetProducts([FromQuery] string? q, CancellationToken cancellationToken)
    {
        return Ok(await productService.GetProductsAsync(q, cancellationToken));
    }
}
