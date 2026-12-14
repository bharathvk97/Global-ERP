using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Tax;

public class TaxCode : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string TaxType { get; set; } = "VAT"; // VAT, GST, CGST, SGST, IGST, WHT, SalesTax, Excise
    public decimal Rate { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
}

public class TaxDocument : TenantEntity
{
    public string DocumentNumber { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "TaxInvoice";
    public DateTime DocumentDate { get; set; }
    public Guid? PartyId { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public string? Irn { get; set; }
    public string? QrPayload { get; set; }
    public string? EInvoiceStatus { get; set; }
    public string? ExternalProvider { get; set; }
    public string? CountryCode { get; set; }
}

public class EWayBill : TenantEntity
{
    public string EWayBillNumber { get; set; } = string.Empty;
    public Guid? InvoiceId { get; set; }
    public string? TransporterName { get; set; }
    public string? VehicleNumber { get; set; }
    public decimal ConsignmentValue { get; set; }
    public decimal DistanceKm { get; set; }
    public DateTime? ValidUntil { get; set; }
    public string Status { get; set; } = "Generated";
    public string? PartAJson { get; set; }
    public string? PartBJson { get; set; }
}

public class HsnSacCode : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = "HSN"; // HSN or SAC
    public decimal? DefaultGstRate { get; set; }
}
