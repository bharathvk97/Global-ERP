using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Pricing;

public class PriceList : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PriceType { get; set; } = "Standard"; // Standard, Wholesale, Retail, Corporate, Contract, Channel, Branch
    public string CurrencyCode { get; set; } = "AED";
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PriceListItem : TenantEntity
{
    public Guid PriceListId { get; set; }
    public PriceList? PriceList { get; set; }
    public Guid ItemId { get; set; }
    public decimal Price { get; set; }
    public Guid? CustomerId { get; set; }
    public string? CustomerGroup { get; set; }
    public Guid? BranchId { get; set; }
}

public class Promotion : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PromotionType { get; set; } = "PercentageDiscount";
    public decimal? Percentage { get; set; }
    public decimal? FixedAmount { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public string? DaysOfWeek { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public decimal? MinQuantity { get; set; }
    public decimal? MinOrderValue { get; set; }
    public decimal? MaxDiscount { get; set; }
    public int? UsageLimit { get; set; }
    public int Priority { get; set; }
    public bool Stackable { get; set; }
    public bool RequiresApproval { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}
