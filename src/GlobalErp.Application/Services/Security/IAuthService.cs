namespace GlobalErp.Application.Services.Security;

public record LoginRequest(string UserName, string Password);
public record LoginResponse(string Token, Guid UserId, string DisplayName, Guid? OrganizationId, Guid? CompanyId, string Language);
public record CurrentUserDto(Guid Id, string UserName, string DisplayName, string Email, Guid? OrganizationId, Guid? CompanyId);

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<CurrentUserDto?> GetUserAsync(Guid userId, CancellationToken ct = default);
}
