using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Inventory;

public class Item : TenantEntity
{
    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public InventoryItemType ItemType { get; set; } = InventoryItemType.FinishedGood;
    public string BaseUom { get; set; } = "EA";
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Barcode { get; set; }
    public string? HsnSacCode { get; set; }
    public bool TrackBatch { get; set; }
    public bool TrackSerial { get; set; }
    public bool TrackExpiry { get; set; }
    public decimal? ReorderLevel { get; set; }
    public decimal? MinStock { get; set; }
    public decimal? MaxStock { get; set; }
    public string ValuationMethod { get; set; } = "WeightedAverage";
    public string RotationMethod { get; set; } = "FIFO";
    public decimal StandardCost { get; set; }
    public decimal SellingPrice { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UnitOfMeasure : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class UomConversion : TenantEntity
{
    public Guid ItemId { get; set; }
    public string FromUom { get; set; } = string.Empty;
    public string ToUom { get; set; } = string.Empty;
    public decimal Factor { get; set; }
}

public class Warehouse : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? BranchId { get; set; }
    public bool AdvancedWmsEnabled { get; set; }
    public bool IsActive { get; set; } = true;
}

public class StockBalance : TenantEntity
{
    public Guid ItemId { get; set; }
    public Item? Item { get; set; }
    public Guid WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal QuantityReserved { get; set; }
    public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;
    public decimal AverageCost { get; set; }
}

public class StockMovement : TenantEntity
{
    public string MovementNumber { get; set; } = string.Empty;
    public DateTime MovementDate { get; set; }
    public StockMovementType MovementType { get; set; }
    public Guid ItemId { get; set; }
    public Guid? FromWarehouseId { get; set; }
    public Guid? ToWarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public string Uom { get; set; } = "EA";
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
    public string? Notes { get; set; }
}

public class StockCount : TenantEntity
{
    public string CountNumber { get; set; } = string.Empty;
    public DateTime CountDate { get; set; }
    public Guid WarehouseId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}
