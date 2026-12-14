using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Notifications;

public class NotificationTemplate : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public NotificationChannel Channel { get; set; }
    public string SubjectTemplate { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = "en";
    public bool IsActive { get; set; } = true;
}

public class NotificationMessage : TenantEntity
{
    public Guid? UserId { get; set; }
    public Guid? TemplateId { get; set; }
    public NotificationTemplate? Template { get; set; }
    public NotificationChannel Channel { get; set; }
    public ModuleCode? Module { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Severity { get; set; } = "Info"; // Info, Warning, Critical
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Sent, Failed, Cancelled
    public string? Error { get; set; }
}
