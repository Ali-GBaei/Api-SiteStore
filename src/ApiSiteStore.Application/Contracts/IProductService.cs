using ApiSiteStore.Application.Models;

namespace ApiSiteStore.Application.Contracts;

public interface IProductService
{
    Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(string? query, CancellationToken cancellationToken = default);
}
