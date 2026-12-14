namespace GlobalErp.Domain.Common;

public interface ITenantScoped
{
    Guid OrganizationId { get; set; }
    Guid? CompanyId { get; set; }
}
