using System.Security.Claims;

namespace GlobalErp.Application.Services.Security;

public interface ITenantContext
{
    Guid? UserId { get; }
    Guid? OrganizationId { get; }
    Guid? CompanyId { get; }
    bool IsAuthenticated { get; }
    void EnsureTenantAccess(Guid organizationId, Guid? companyId = null);
}

public static class ClaimTypesExt
{
    public const string OrganizationId = "org_id";
    public const string CompanyId = "company_id";
}
