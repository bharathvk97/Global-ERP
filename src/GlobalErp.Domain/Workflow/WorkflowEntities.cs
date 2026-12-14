using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Workflow;

public class WorkflowDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ModuleCode Module { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? TriggerConditionJson { get; set; }
    public ICollection<WorkflowStep> Steps { get; set; } = new List<WorkflowStep>();
}

public class WorkflowStep : BaseEntity
{
    public Guid WorkflowDefinitionId { get; set; }
    public WorkflowDefinition? WorkflowDefinition { get; set; }
    public int StepOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ApproverType { get; set; } = "Role"; // Role, User, Department, AmountBased
    public string? ApproverValue { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public bool IsParallel { get; set; }
    public int? EscalationHours { get; set; }
}

public class WorkflowInstance : TenantEntity
{
    public Guid WorkflowDefinitionId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Submitted;
    public int CurrentStepOrder { get; set; } = 1;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
}

public class WorkflowAction : TenantEntity
{
    public Guid WorkflowInstanceId { get; set; }
    public int StepOrder { get; set; }
    public WorkflowActionType ActionType { get; set; }
    public Guid ActorUserId { get; set; }
    public string? Comments { get; set; }
    public DateTime ActionAtUtc { get; set; } = DateTime.UtcNow;
}
