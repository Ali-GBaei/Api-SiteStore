using System.Net.Http.Headers;
using System.Net.Http.Json;
using ApiSiteStore.Mvc.Models;

namespace ApiSiteStore.Mvc.Services;

public class ApiClient(IHttpClientFactory httpClientFactory)
{
    private const string ClientName = "StoreApi";

    public async Task<List<ProductViewModel>> GetProductsAsync(string? query, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(ClientName);
        var uri = string.IsNullOrWhiteSpace(query) ? "api/products" : $"api/products?q={Uri.EscapeDataString(query)}";
        return await client.GetFromJsonAsync<List<ProductViewModel>>(uri, cancellationToken) ?? [];
    }

    public async Task<AuthResultViewModel?> LoginAsync(LoginViewModel model, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(ClientName);
        var response = await client.PostAsJsonAsync("api/auth/login", model, cancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthResultViewModel>(cancellationToken: cancellationToken);
    }

    public async Task<AuthResultViewModel?> RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(ClientName);
        var response = await client.PostAsJsonAsync("api/auth/register", model, cancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthResultViewModel>(cancellationToken: cancellationToken);
    }

    public async Task<ProfileViewModel?> GetProfileAsync(string token, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(ClientName);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("api/profile", cancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ProfileViewModel>(cancellationToken: cancellationToken);
    }
}
