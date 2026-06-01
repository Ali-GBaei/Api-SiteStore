using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiSiteStore.Application.Contracts;
using ApiSiteStore.Application.Models;
using ApiSiteStore.Domain.Entities;
using ApiSiteStore.Infrastructure.Data;
using ApiSiteStore.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ApiSiteStore.Infrastructure.Services;

public class AuthService(AppDbContext dbContext, IConfiguration configuration) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Users.AnyAsync(x => x.Email == request.Email.Trim().ToLowerInvariant(), cancellationToken))
        {
            throw new InvalidOperationException("کاربر با این ایمیل قبلاً ثبت‌نام کرده است.");
        }

        var (hash, salt) = PasswordSecurity.HashPassword(request.Password);
        var user = new AppUser
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = hash,
            PasswordSalt = salt
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email, cancellationToken)
            ?? throw new UnauthorizedAccessException("ایمیل یا رمز عبور اشتباه است.");

        if (!PasswordSecurity.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            throw new UnauthorizedAccessException("ایمیل یا رمز عبور اشتباه است.");
        }

        return BuildResponse(user);
    }

    public async Task<UserProfileDto?> GetProfileAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Where(x => x.Email == email.ToLowerInvariant())
            .Select(x => new UserProfileDto(x.Id, x.FullName, x.Email, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        return user;
    }

    private AuthResponse BuildResponse(AppUser user)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "ApiSiteStore";
        var audience = configuration["Jwt:Audience"] ?? "ApiSiteStore.Client";
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing.");

        var expiresAtUtc = DateTime.UtcNow.AddHours(8);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email)
            ]),
            Expires = expiresAtUtc,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        return new AuthResponse(handler.WriteToken(token), user.FullName, user.Email, expiresAtUtc);
    }
}
