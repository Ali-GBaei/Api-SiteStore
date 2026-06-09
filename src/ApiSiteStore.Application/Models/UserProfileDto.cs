namespace ApiSiteStore.Application.Models;

public record UserProfileDto(int Id, string FullName, string Email, DateTime CreatedAtUtc);
