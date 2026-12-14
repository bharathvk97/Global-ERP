using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Analytics;

public class ReportDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ModuleCode Module { get; set; }
    public string? QueryKey { get; set; }
    public string? LayoutJson { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DashboardDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Audience { get; set; } = "Management"; // Management, Department, Branch, Industry
    public IndustryCode? IndustryCode { get; set; }
    public string WidgetsJson { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
}

public class KpiDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string FormulaKey { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public ModuleCode? Module { get; set; }
    public IndustryCode? IndustryCode { get; set; }
    public bool IsActive { get; set; } = true;
}
