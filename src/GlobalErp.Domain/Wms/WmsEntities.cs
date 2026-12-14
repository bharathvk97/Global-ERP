using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Wms;

public class WarehouseZone : TenantEntity
{
    public Guid WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class StorageLocation : TenantEntity
{
    public Guid WarehouseId { get; set; }
    public Guid? ZoneId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Bin { get; set; }
    public string? QrCode { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Pallet : TenantEntity
{
    public string PalletId { get; set; } = string.Empty;
    public Guid? WarehouseId { get; set; }
    public Guid? LocationId { get; set; }
    public string Status { get; set; } = "Available";
}

public class WmsTask : TenantEntity
{
    public string TaskNumber { get; set; } = string.Empty;
    public string TaskType { get; set; } = "PutAway"; // PutAway, Pick, Pack, Count, Transfer
    public Guid WarehouseId { get; set; }
    public Guid? AssignedEmployeeId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public DateTime? CompletedAtUtc { get; set; }
}

public class ScanEvent : TenantEntity
{
    public string ScanType { get; set; } = "Barcode"; // Barcode, QR
    public string ScanValue { get; set; } = string.Empty;
    public Guid? LocationId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
    public DateTime ScannedAtUtc { get; set; } = DateTime.UtcNow;
}
