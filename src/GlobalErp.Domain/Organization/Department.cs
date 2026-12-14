using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Organization;

public class Department : TenantEntity
{
    public Guid? ParentDepartmentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? CostCenterId { get; set; }
    public bool IsActive { get; set; } = true;
}
