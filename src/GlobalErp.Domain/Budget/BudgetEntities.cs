using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Budget;

public class BudgetPlan : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public BudgetPeriodType PeriodType { get; set; } = BudgetPeriodType.Annual;
    public string CurrencyCode { get; set; } = "AED";
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}

public class BudgetLine : TenantEntity
{
    public Guid BudgetPlanId { get; set; }
    public BudgetPlan? BudgetPlan { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? CostCenterId { get; set; }
    public Guid? AccountId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public decimal CommittedAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public decimal RemainingAmount => AllocatedAmount - CommittedAmount - ActualAmount;
}

public class TargetDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TargetType { get; set; } = "Revenue"; // Revenue, Profit, SalesQty, Collection, Productivity
    public Guid? CompanyIdScope { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? EmployeeId { get; set; }
    public int Year { get; set; }
    public int? Month { get; set; }
    public decimal TargetValue { get; set; }
    public decimal ActualValue { get; set; }
    public string CurrencyCode { get; set; } = "AED";
}

public class ManagementAlert : TenantEntity
{
    public string AlertType { get; set; } = string.Empty; // BudgetOverrun, OverduePayment, StockDiscrepancy, Underperformance, Compliance
    public string Severity { get; set; } = "Medium";
    public string Title { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public Guid? ResponsibleUserId { get; set; }
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "Open";
    public Guid? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }
}
