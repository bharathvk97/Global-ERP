using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Production;

public class BillOfMaterials : TenantEntity
{
    public string BomCode { get; set; } = string.Empty;
    public Guid FinishedItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public ICollection<BomLine> Lines { get; set; } = new List<BomLine>();
}

public class BomLine : BaseEntity
{
    public Guid BillOfMaterialsId { get; set; }
    public BillOfMaterials? BillOfMaterials { get; set; }
    public Guid ComponentItemId { get; set; }
    public decimal Quantity { get; set; }
    public string Uom { get; set; } = "EA";
    public string ComponentType { get; set; } = "RawMaterial";
    public decimal ScrapPercent { get; set; }
}

public class ProductionBatch : TenantEntity
{
    public string BatchNumber { get; set; } = string.Empty;
    public Guid? BomId { get; set; }
    public Guid FinishedItemId { get; set; }
    public Guid? FactoryBranchId { get; set; }
    public DateTime PlannedStart { get; set; }
    public DateTime? ActualStart { get; set; }
    public DateTime? ActualEnd { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal ProducedQuantity { get; set; }
    public decimal WastageQuantity { get; set; }
    public decimal MaterialCost { get; set; }
    public decimal LabourCost { get; set; }
    public decimal PackagingCost { get; set; }
    public decimal OverheadCost { get; set; }
    public decimal TotalCost { get; set; }
    public decimal CostPerUnit { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public DateTime? ExpiryDate { get; set; }
}

public class ProductionConsumption : TenantEntity
{
    public Guid ProductionBatchId { get; set; }
    public Guid ItemId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal ActualQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public string Uom { get; set; } = "EA";
}
