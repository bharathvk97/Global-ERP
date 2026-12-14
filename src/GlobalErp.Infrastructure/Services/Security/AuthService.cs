using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GlobalErp.Application.Services.Security;
using GlobalErp.Infrastructure.Identity;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GlobalErp.Infrastructure.Services.Security;

public class AuthService : IAuthService
{
    private readonly ErpDbContext _db;
    private readonly IConfiguration _config;
    private readonly ISigningKeyProvider _signingKeys;

    public AuthService(ErpDbContext db, IConfiguration config, ISigningKeyProvider signingKeys)
    {
        _db = db;
        _config = config;
        _signingKeys = signingKeys;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == request.UserName && u.IsActive, ct);
        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
            return null;

        // Avoid rowversion concurrency conflicts on high-frequency login updates.
        await _db.Users.Where(u => u.Id == user.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.LastLoginAtUtc, DateTime.UtcNow), ct);

        var keyBytes = await _signingKeys.GetJwtSigningKeyAsync(ct);
        var key = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new("display_name", user.DisplayName),
            new(ClaimTypesExt.OrganizationId, user.OrganizationId?.ToString() ?? string.Empty),
            new(ClaimTypesExt.CompanyId, user.DefaultCompanyId?.ToString() ?? string.Empty)
        };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "GlobalErp",
            audience: _config["Jwt:Audience"] ?? "GlobalErp",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: creds);
        return new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.Id,
            user.DisplayName,
            user.OrganizationId,
            user.DefaultCompanyId,
            user.PreferredLanguage);
    }

    public async Task<CurrentUserDto?> GetUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        return user is null
            ? null
            : new CurrentUserDto(user.Id, user.UserName, user.DisplayName, user.Email, user.OrganizationId, user.DefaultCompanyId);
    }
}
