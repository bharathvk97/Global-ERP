using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Organization;

public class Organization : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string DefaultLanguage { get; set; } = "en";
    public string ReportingCurrency { get; set; } = "USD";
    public bool IsActive { get; set; } = true;
    public ICollection<Company> Companies { get; set; } = new List<Company>();
}
