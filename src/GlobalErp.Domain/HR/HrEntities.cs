using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.HR;

public class Employee : TenantEntity
{
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Designation { get; set; }
    public Guid? ManagerId { get; set; }
    public DateTime JoinDate { get; set; }
    public DateTime? ExitDate { get; set; }
    public string EmploymentType { get; set; } = "Permanent";
    public string Status { get; set; } = "Active";
    public string? NationalId { get; set; }
    public Guid? UserId { get; set; }
}

public class AttendanceRecord : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public DateTime AttendanceDate { get; set; }
    public DateTime? CheckInUtc { get; set; }
    public DateTime? CheckOutUtc { get; set; }
    public string? ShiftCode { get; set; }
    public decimal WorkedHours { get; set; }
    public string Status { get; set; } = "Present";
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}

public class LeaveRequest : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public string LeaveType { get; set; } = "Annual";
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal Days { get; set; }
    public string? Reason { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}

public class PayrollRun : TenantEntity
{
    public string RunNumber { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public decimal TotalGross { get; set; }
    public decimal TotalNet { get; set; }
}

public class PayrollLine : BaseEntity
{
    public Guid PayrollRunId { get; set; }
    public PayrollRun? PayrollRun { get; set; }
    public Guid EmployeeId { get; set; }
    public decimal Basic { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal Overtime { get; set; }
    public decimal Incentives { get; set; }
    public decimal NetPay { get; set; }
}

public class SalaryComponent : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ComponentType { get; set; } = "Earning"; // Earning, Deduction
    public bool IsTaxable { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class EmployeeClaim : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public string ClaimType { get; set; } = "Expense";
    public DateTime ClaimDate { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public string? Description { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
}
