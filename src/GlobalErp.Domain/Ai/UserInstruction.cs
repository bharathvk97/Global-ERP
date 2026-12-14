using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Ai;

/// <summary>
/// Stores user / company operational instructions and AI prompts in SQL Server.
/// Used by module AI agents and as auditable business guidance.
/// </summary>
public class UserInstruction : TenantEntity
{
    public Guid? UserId { get; set; }
    public ModuleCode Module { get; set; }
    public string InstructionType { get; set; } = "Operational"; // Operational, AIPrompt, Policy, SOP
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;
    public bool ApplyToAiAgents { get; set; } = true;
    public string LanguageCode { get; set; } = "en";
    public DateTime? EffectiveFromUtc { get; set; }
    public DateTime? EffectiveToUtc { get; set; }
}
