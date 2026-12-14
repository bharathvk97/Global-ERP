using System.Security.Cryptography;
using GlobalErp.Application.Services.Security;
using GlobalErp.Domain.Security;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GlobalErp.Infrastructure.Services.Security;

public class SigningKeyProvider : ISigningKeyProvider
{
    public const string JwtSigningKeyName = "JwtSigningKey";
    private readonly IServiceScopeFactory _scopeFactory;
    private byte[]? _cached;

    public SigningKeyProvider(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task<byte[]> GetJwtSigningKeyAsync(CancellationToken ct = default)
    {
        if (_cached is { Length: > 0 }) return _cached;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();

        var setting = await db.RuntimeSettings.FirstOrDefaultAsync(x => x.Key == JwtSigningKeyName, ct);
        if (setting is null)
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            setting = new RuntimeSetting
            {
                Key = JwtSigningKeyName,
                Value = Convert.ToBase64String(bytes)
            };
            db.RuntimeSettings.Add(setting);
            await db.SaveChangesAsync(ct);
            _cached = bytes;
            return _cached;
        }

        _cached = Convert.FromBase64String(setting.Value);
        return _cached;
    }
}
