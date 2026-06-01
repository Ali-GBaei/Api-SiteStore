namespace ApiSiteStore.Application.Models;

public record AuthResponse(string Token, string FullName, string Email, DateTime ExpiresAtUtc);
