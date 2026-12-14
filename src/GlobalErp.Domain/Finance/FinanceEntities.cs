using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Finance;

public class ChartOfAccount : TenantEntity
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public Guid? ParentAccountId { get; set; }
    public bool IsPostingAccount { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string? CurrencyCode { get; set; }
}

public class FiscalPeriod : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsClosed { get; set; }
    public bool IsAdjustmentPeriod { get; set; }
}

public class JournalEntry : TenantEntity
{
    public string JournalNumber { get; set; } = string.Empty;
    public DateTime JournalDate { get; set; }
    public string? Description { get; set; }
    public JournalStatus Status { get; set; } = JournalStatus.Draft;
    public string CurrencyCode { get; set; } = "AED";
    public decimal ExchangeRate { get; set; } = 1;
    public string SourceModule { get; set; } = "Manual";
    public Guid? SourceDocumentId { get; set; }
    public ICollection<JournalLine> Lines { get; set; } = new List<JournalLine>();
}

public class JournalLine : BaseEntity
{
    public Guid JournalEntryId { get; set; }
    public JournalEntry? JournalEntry { get; set; }
    public Guid AccountId { get; set; }
    public ChartOfAccount? Account { get; set; }
    public Guid? CostCenterId { get; set; }
    public Guid? ProfitCenterId { get; set; }
    public string? Description { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
}

public class BankAccount : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "AED";
    public Guid? GlAccountId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Payment : TenantEntity
{
    public string PaymentNumber { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public string PartyType { get; set; } = "Supplier"; // Supplier, Customer, Employee
    public Guid PartyId { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public Guid? BankAccountId { get; set; }
    public string PaymentMethod { get; set; } = "BankTransfer";
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public string? Reference { get; set; }
}

public class Receipt : TenantEntity
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public Guid? BankAccountId { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}

public class FixedAsset : TenantEntity
{
    public string AssetCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime AcquisitionDate { get; set; }
    public decimal AcquisitionCost { get; set; }
    public string DepreciationMethod { get; set; } = "StraightLine";
    public int UsefulLifeMonths { get; set; }
    public decimal SalvageValue { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public Guid? GlAssetAccountId { get; set; }
    public Guid? BranchId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AccountingMapping : TenantEntity
{
    public string EventCode { get; set; } = string.Empty; // POS_SALE, STOCK_ISSUE, PAYROLL, etc.
    public string? DebitAccountCode { get; set; }
    public string? CreditAccountCode { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
