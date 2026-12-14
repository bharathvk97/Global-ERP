using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Ai;

public class AiAgentDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty; // Prediction, Recommendation, Automation, Voice
    public string? ModuleScope { get; set; }
    public string? ConfigurationJson { get; set; }
    public bool IsActive { get; set; } = true;
    public bool RequiresHumanApproval { get; set; } = true;
}

public class AiRecommendation : TenantEntity
{
    public Guid? AgentId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public decimal? Confidence { get; set; }
    public string Status { get; set; } = "Open"; // Open, Accepted, Rejected, Executed
    public Guid? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }
}

public class VoiceOperationLog : TenantEntity
{
    public Guid UserId { get; set; }
    public string Transcript { get; set; } = string.Empty;
    public string? Intent { get; set; }
    public string? Result { get; set; }
    public bool Success { get; set; }
}
