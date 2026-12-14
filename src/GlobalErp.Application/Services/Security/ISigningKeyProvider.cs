namespace GlobalErp.Application.Services.Security;

public interface ISigningKeyProvider
{
    Task<byte[]> GetJwtSigningKeyAsync(CancellationToken ct = default);
}
