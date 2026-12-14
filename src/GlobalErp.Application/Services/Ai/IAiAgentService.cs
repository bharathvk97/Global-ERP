using GlobalErp.Domain.Enums;

namespace GlobalErp.Application.Services.Ai;

public interface IAiAgentService
{
    Task<IReadOnlyList<object>> ListAgentsAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, CancellationToken ct = default);
    Task<object> UpsertAgentAsync(UpsertAiAgentRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListRecommendationsAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, CancellationToken ct = default);
    Task<object> RunModuleAgentAsync(RunAiAgentRequest request, CancellationToken ct = default);
    Task UpdateRecommendationStatusAsync(Guid recommendationId, string status, CancellationToken ct = default);
}

public class UpsertAiAgentRequest
{
    public Guid? Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Purpose { get; set; } = "Recommendation";
    public string? ModuleScope { get; set; }
    public string? ConfigurationJson { get; set; }
    public bool IsActive { get; set; } = true;
    public bool RequiresHumanApproval { get; set; } = true;
}

public class RunAiAgentRequest
{
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? UserId { get; set; }
    public ModuleCode Module { get; set; }
    public string? AgentCode { get; set; }
    public string? ContextJson { get; set; }
    public string? UserPrompt { get; set; }
}
