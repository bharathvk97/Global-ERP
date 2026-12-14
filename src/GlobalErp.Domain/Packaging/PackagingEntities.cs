using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Packaging;

public class PackageDefinition : TenantEntity
{
    public string PackageCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PackageType { get; set; } = "Carton"; // Item, Pair, Loose, Pack, Box, Carton, Pallet, Custom
    public bool IsCustomerSpecific { get; set; }
    public Guid? CustomerId { get; set; }
    public bool AllowMixedProducts { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PackageInstance : TenantEntity
{
    public string PackageInstanceId { get; set; } = string.Empty;
    public Guid PackageDefinitionId { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public Guid? WarehouseId { get; set; }
    public Guid? LocationId { get; set; }
    public string Status { get; set; } = "Open";
    public DateTime? PackedAtUtc { get; set; }
    public string? BatchNumber { get; set; }
    public ICollection<PackageContent> Contents { get; set; } = new List<PackageContent>();
}

public class PackageContent : BaseEntity
{
    public Guid PackageInstanceId { get; set; }
    public PackageInstance? PackageInstance { get; set; }
    public Guid ItemId { get; set; }
    public string? Sku { get; set; }
    public string? Colour { get; set; }
    public string? Size { get; set; }
    public decimal Quantity { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
}
