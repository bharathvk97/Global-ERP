using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Organization;

public class Branch : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BranchType { get; set; } = "Office"; // Office, Shop, Factory, Warehouse, Outlet, Hotel, Clinic, Hospital
    public string? AddressLine1 { get; set; }
    public string? City { get; set; }
    public string? CountryCode { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}
