using GlobalErp.Domain.Enums;

namespace GlobalErp.Application.Services.Notifications;

public interface INotificationService
{
    Task<IReadOnlyList<object>> ListTemplatesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<object> UpsertTemplateAsync(UpsertNotificationTemplateRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListMessagesAsync(Guid organizationId, Guid? companyId, Guid? userId, bool unreadOnly = false, CancellationToken ct = default);
    Task<object> SendAsync(SendNotificationRequest request, CancellationToken ct = default);
    Task MarkReadAsync(Guid messageId, CancellationToken ct = default);
    Task<int> CountUnreadAsync(Guid organizationId, Guid? userId, CancellationToken ct = default);
}

public class UpsertNotificationTemplateRequest
{
    public Guid? Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public NotificationChannel Channel { get; set; } = NotificationChannel.InApp;
    public string SubjectTemplate { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = "en";
    public bool IsActive { get; set; } = true;
}

public class SendNotificationRequest
{
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? TemplateId { get; set; }
    public NotificationChannel Channel { get; set; } = NotificationChannel.InApp;
    public ModuleCode? Module { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Severity { get; set; } = "Info";
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
}
