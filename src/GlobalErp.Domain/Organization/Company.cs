using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Organization;

public class Company : BaseEntity
{
    public Guid OrganizationId { get; set; }
    public Organization? Organization { get; set; }
    public Guid? ParentCompanyId { get; set; }
    public Company? ParentCompany { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string CountryCode { get; set; } = "AE";
    public string FunctionalCurrency { get; set; } = "AED";
    public string? TaxRegistrationNumber { get; set; }
    public string? Gstin { get; set; }
    public IndustryCode PrimaryIndustry { get; set; } = IndustryCode.Custom;
    public string BusinessStructure { get; set; } = "Mainland"; // Mainland, FreeZone, Offshore
    public bool IsActive { get; set; } = true;
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    public ICollection<Department> Departments { get; set; } = new List<Department>();
    public ICollection<CompanyIndustry> Industries { get; set; } = new List<CompanyIndustry>();
}
