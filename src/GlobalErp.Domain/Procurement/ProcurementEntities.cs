using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Procurement;

public class Supplier : TenantEntity
{
    public string SupplierCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? TaxNumber { get; set; }
    public string? Address { get; set; }
    public string? CountryCode { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public int CreditDays { get; set; }
    public string ApprovalStatus { get; set; } = "Pending";
    public bool IsActive { get; set; } = true;
}

public class PurchaseRequisition : TenantEntity
{
    public string RequisitionNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public Guid? RequestedByEmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public string? Notes { get; set; }
    public ICollection<PurchaseRequisitionLine> Lines { get; set; } = new List<PurchaseRequisitionLine>();
}

public class PurchaseRequisitionLine : BaseEntity
{
    public Guid PurchaseRequisitionId { get; set; }
    public PurchaseRequisition? PurchaseRequisition { get; set; }
    public Guid? ItemId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Uom { get; set; } = "EA";
    public DateTime? RequiredDate { get; set; }
}

public class PurchaseOrder : TenantEntity
{
    public string PoNumber { get; set; } = string.Empty;
    public DateTime PoDate { get; set; }
    public Guid SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public string CurrencyCode { get; set; } = "AED";
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public Guid? BranchId { get; set; }
    public ICollection<PurchaseOrderLine> Lines { get; set; } = new List<PurchaseOrderLine>();
}

public class PurchaseOrderLine : BaseEntity
{
    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }
    public Guid ItemId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Uom { get; set; } = "EA";
    public decimal UnitPrice { get; set; }
    public decimal TaxRate { get; set; }
    public decimal LineTotal { get; set; }
}

public class GoodsReceipt : TenantEntity
{
    public string GrnNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public Guid SupplierId { get; set; }
    public Guid WarehouseId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}

public class SupplierInvoice : TenantEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public Guid SupplierId { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public decimal Amount { get; set; }
    public decimal TaxAmount { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public DateTime? DueDate { get; set; }
}
