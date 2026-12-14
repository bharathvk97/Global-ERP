using GlobalErp.Domain.Enums;

namespace GlobalErp.Application.Services.Ai;

public interface IUserInstructionService
{
    Task<IReadOnlyList<object>> ListAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, Guid? userId = null, CancellationToken ct = default);
    Task<object> UpsertAsync(UpsertUserInstructionRequest request, CancellationToken ct = default);
    Task DeactivateAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetActiveInstructionTextsForAiAsync(Guid organizationId, Guid? companyId, ModuleCode module, CancellationToken ct = default);
}

public class UpsertUserInstructionRequest
{
    public Guid? Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? UserId { get; set; }
    public ModuleCode Module { get; set; }
    public string InstructionType { get; set; } = "Operational";
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;
    public bool ApplyToAiAgents { get; set; } = true;
    public string LanguageCode { get; set; } = "en";
}
