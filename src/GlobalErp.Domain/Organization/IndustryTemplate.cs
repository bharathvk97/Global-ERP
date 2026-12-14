using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Organization;

public class IndustryTemplate : BaseEntity
{
    public IndustryCode Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ModuleActivationsJson { get; set; }
    public string? DefaultFormsJson { get; set; }
    public string? DefaultWorkflowsJson { get; set; }
    public string? DefaultKpisJson { get; set; }
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}

public class CompanyIndustry : TenantEntity
{
    public IndustryCode IndustryCode { get; set; }
    public Guid IndustryTemplateId { get; set; }
    public IndustryTemplate? IndustryTemplate { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime ActivatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? CustomizationNotes { get; set; }
}

public class Country : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;
    public bool IsRtl { get; set; }
    public string? TaxSystem { get; set; }
    public bool SupportsEInvoicing { get; set; }
}

public class Currency : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public int DecimalPlaces { get; set; } = 2;
}

public class ExchangeRate : BaseEntity
{
    public string FromCurrency { get; set; } = string.Empty;
    public string ToCurrency { get; set; } = string.Empty;
    public DateTime RateDate { get; set; }
    public decimal Rate { get; set; }
    public string Source { get; set; } = "Manual";
}

public class Language : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsRtl { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CostCenter : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? BranchId { get; set; }
    public Guid? DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ProfitCenter : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
