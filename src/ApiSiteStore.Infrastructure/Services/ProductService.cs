using ApiSiteStore.Application.Contracts;
using ApiSiteStore.Application.Models;
using ApiSiteStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiSiteStore.Infrastructure.Services;

public class ProductService(AppDbContext dbContext) : IProductService
{
    public async Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(string? query, CancellationToken cancellationToken = default)
    {
        var productsQuery = dbContext.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            productsQuery = productsQuery.Where(x => x.Name.Contains(term) || x.Description.Contains(term));
        }

        return await productsQuery
            .OrderByDescending(x => x.Id)
            .Select(x => new ProductDto(x.Id, x.Name, x.Description, x.Price, x.ImageUrl))
            .ToListAsync(cancellationToken);
    }
}
