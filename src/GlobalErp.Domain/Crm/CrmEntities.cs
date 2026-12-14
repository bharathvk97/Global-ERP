using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Crm;

public class Customer : TenantEntity
{
    public string CustomerCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CustomerType { get; set; } = "Retail"; // Retail, Wholesale, Corporate, HotelRestaurant, etc.
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? TaxNumber { get; set; }
    public string? BillingAddress { get; set; }
    public string? ShippingAddress { get; set; }
    public string? CountryCode { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public decimal CreditLimit { get; set; }
    public int CreditDays { get; set; }
    public string? CustomerGroup { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Lead : TenantEntity
{
    public string LeadNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Source { get; set; } = "Website";
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public Guid? AssignedToEmployeeId { get; set; }
    public Guid? ConvertedCustomerId { get; set; }
    public decimal? EstimatedValue { get; set; }
    public string? Notes { get; set; }
}

public class Campaign : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Channel { get; set; } = "Digital";
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CustomerInteraction : TenantEntity
{
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public string InteractionType { get; set; } = "Call";
    public DateTime InteractionAtUtc { get; set; } = DateTime.UtcNow;
    public string? Subject { get; set; }
    public string? Notes { get; set; }
    public Guid? OwnerEmployeeId { get; set; }
}

public class CustomerComplaint : TenantEntity
{
    public string ComplaintNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public DateTime OpenedAtUtc { get; set; } = DateTime.UtcNow;
    public string Subject { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Open";
    public DateTime? ClosedAtUtc { get; set; }
}
