using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Industries;

/// <summary>
/// Shared operational header for industry-specific transactions.
/// Industry-specific attributes live in EntityExtensionValue / dedicated child tables.
/// </summary>
public class IndustryOperation : TenantEntity
{
    public IndustryCode IndustryCode { get; set; }
    public string OperationType { get; set; } = string.Empty; // JobCard, RoomStay, Appointment, ProductionRun, VanTrip, etc.
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime OperationDate { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? EmployeeId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public decimal? Amount { get; set; }
    public string? Notes { get; set; }
    public string? ExternalReference { get; set; }
}

public class Vehicle : TenantEntity
{
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? Make { get; set; }
    public string? Model { get; set; }
    public string? Vin { get; set; }
    public Guid? CustomerId { get; set; }
    public int? Year { get; set; }
}

public class Patient : TenantEntity
{
    public string PatientNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Gender { get; set; }
    public string? BloodGroup { get; set; }
    public IndustryCode ClinicType { get; set; } = IndustryCode.DentalClinic;
}

public class Appointment : TenantEntity
{
    public string AppointmentNumber { get; set; } = string.Empty;
    public Guid? PatientId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? BranchId { get; set; }
    public DateTime StartAtUtc { get; set; }
    public DateTime EndAtUtc { get; set; }
    public string ServiceType { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public IndustryCode IndustryCode { get; set; }
}

public class HospitalBed : TenantEntity
{
    public string BedNumber { get; set; } = string.Empty;
    public string Ward { get; set; } = string.Empty;
    public string? RoomNumber { get; set; }
    public string BedType { get; set; } = "General";
    public string Status { get; set; } = "Available"; // Available, Occupied, Maintenance
    public Guid? BranchId { get; set; }
}

public class Admission : TenantEntity
{
    public string AdmissionNumber { get; set; } = string.Empty;
    public Guid PatientId { get; set; }
    public Guid? BedId { get; set; }
    public DateTime AdmittedAtUtc { get; set; }
    public DateTime? DischargedAtUtc { get; set; }
    public string? Diagnosis { get; set; }
    public string Status { get; set; } = "Admitted";
    public Guid? AttendingDoctorId { get; set; }
}

public class HotelRoom : TenantEntity
{
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = "Standard";
    public int Capacity { get; set; } = 2;
    public string Status { get; set; } = "Available";
    public Guid? BranchId { get; set; }
    public decimal BaseRate { get; set; }
}

public class HotelReservation : TenantEntity
{
    public string ReservationNumber { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public Guid? RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public decimal? Rate { get; set; }
}

public class Project : TenantEntity
{
    public string ProjectCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public decimal? BudgetAmount { get; set; }
    public string? ProjectType { get; set; } // FixedPrice, T&M, AMC, Retainer
}

public class ProjectTask : TenantEntity
{
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid? AssignedEmployeeId { get; set; }
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "Open";
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
}

public class MenuItem : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Guid? RecipeBomId { get; set; }
    public bool IsActive { get; set; } = true;
    public IndustryCode IndustryCode { get; set; } = IndustryCode.Restaurant;
}
