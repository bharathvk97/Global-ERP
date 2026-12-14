using System.Security.Claims;
using GlobalErp.Application.Services.Security;
using Microsoft.AspNetCore.Http;

namespace GlobalErp.Infrastructure.Services.Security;

public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _http;

    public TenantContext(IHttpContextAccessor http) => _http = http;

    private ClaimsPrincipal? User => _http.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid? UserId => ParseGuid(User?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User?.FindFirstValue("sub"));

    public Guid? OrganizationId => ParseGuid(User?.FindFirstValue(ClaimTypesExt.OrganizationId));

    public Guid? CompanyId => ParseGuid(User?.FindFirstValue(ClaimTypesExt.CompanyId));

    public void EnsureTenantAccess(Guid organizationId, Guid? companyId = null)
    {
        if (!IsAuthenticated)
            throw new UnauthorizedAccessException("Authentication required.");

        if (OrganizationId is null || OrganizationId != organizationId)
            throw new UnauthorizedAccessException("Organization access denied.");

        if (companyId.HasValue && CompanyId.HasValue && CompanyId != companyId)
            throw new UnauthorizedAccessException("Company access denied.");
    }

    private static Guid? ParseGuid(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;
}
