namespace GlobalErp.Domain.Common;

public abstract class TenantEntity : BaseEntity, ITenantScoped
{
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
}
