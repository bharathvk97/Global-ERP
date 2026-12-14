using GlobalErp.Application.Services.Notifications;
using GlobalErp.Domain.Notifications;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GlobalErp.Infrastructure.Services.Notifications;

public class NotificationService : INotificationService
{
    private readonly ErpDbContext _db;
    public NotificationService(ErpDbContext db) => _db = db;

    public async Task<IReadOnlyList<object>> ListTemplatesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.NotificationTemplates.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == null || x.CompanyId == companyId) && x.IsActive)
            .OrderBy(x => x.Code)
            .Select(x => (object)new { x.Id, x.Code, x.Name, Channel = x.Channel.ToString(), x.SubjectTemplate, x.LanguageCode, x.IsActive })
            .ToListAsync(ct);

    public async Task<object> UpsertTemplateAsync(UpsertNotificationTemplateRequest request, CancellationToken ct = default)
    {
        NotificationTemplate entity;
        if (request.Id is Guid id)
        {
            entity = await _db.NotificationTemplates.FirstAsync(x => x.Id == id, ct);
            entity.Code = request.Code;
            entity.Name = request.Name;
            entity.Channel = request.Channel;
            entity.SubjectTemplate = request.SubjectTemplate;
            entity.BodyTemplate = request.BodyTemplate;
            entity.LanguageCode = request.LanguageCode;
            entity.IsActive = request.IsActive;
            entity.CompanyId = request.CompanyId;
        }
        else
        {
            entity = new NotificationTemplate
            {
                OrganizationId = request.OrganizationId,
                CompanyId = request.CompanyId,
                Code = request.Code,
                Name = request.Name,
                Channel = request.Channel,
                SubjectTemplate = request.SubjectTemplate,
                BodyTemplate = request.BodyTemplate,
                LanguageCode = request.LanguageCode,
                IsActive = request.IsActive
            };
            _db.NotificationTemplates.Add(entity);
        }
        await _db.SaveChangesAsync(ct);
        return new { entity.Id, entity.Code, entity.Name };
    }

    public async Task<IReadOnlyList<object>> ListMessagesAsync(Guid organizationId, Guid? companyId, Guid? userId, bool unreadOnly = false, CancellationToken ct = default)
    {
        var q = _db.NotificationMessages.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == null || x.CompanyId == companyId));
        if (userId is Guid uid)
            q = q.Where(x => x.UserId == null || x.UserId == uid);
        if (unreadOnly)
            q = q.Where(x => !x.IsRead);
        return await q.OrderByDescending(x => x.CreatedAtUtc).Take(100)
            .Select(x => (object)new
            {
                x.Id, x.Subject, x.Body, Channel = x.Channel.ToString(), Module = x.Module.HasValue ? x.Module.ToString() : null,
                x.Severity, x.IsRead, x.Status, x.SentAtUtc, x.RelatedEntityType, x.RelatedEntityId
            }).ToListAsync(ct);
    }

    public async Task<object> SendAsync(SendNotificationRequest request, CancellationToken ct = default)
    {
        var subject = request.Subject;
        var body = request.Body;
        if (request.TemplateId is Guid tid)
        {
            var template = await _db.NotificationTemplates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tid, ct);
            if (template is not null)
            {
                if (string.IsNullOrWhiteSpace(subject)) subject = template.SubjectTemplate;
                if (string.IsNullOrWhiteSpace(body)) body = template.BodyTemplate;
            }
        }

        var msg = new NotificationMessage
        {
            OrganizationId = request.OrganizationId,
            CompanyId = request.CompanyId,
            UserId = request.UserId,
            TemplateId = request.TemplateId,
            Channel = request.Channel,
            Module = request.Module,
            Subject = subject,
            Body = body,
            Severity = request.Severity,
            RelatedEntityType = request.RelatedEntityType,
            RelatedEntityId = request.RelatedEntityId,
            Status = "Sent",
            SentAtUtc = DateTime.UtcNow,
            IsRead = false
        };
        _db.NotificationMessages.Add(msg);
        await _db.SaveChangesAsync(ct);
        return new { msg.Id, msg.Subject, msg.Status, msg.SentAtUtc };
    }

    public async Task MarkReadAsync(Guid messageId, CancellationToken ct = default)
    {
        var msg = await _db.NotificationMessages.FirstAsync(x => x.Id == messageId, ct);
        msg.IsRead = true;
        msg.ReadAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<int> CountUnreadAsync(Guid organizationId, Guid? userId, CancellationToken ct = default)
    {
        var q = _db.NotificationMessages.Where(x => x.OrganizationId == organizationId && !x.IsRead);
        if (userId is Guid uid)
            q = q.Where(x => x.UserId == null || x.UserId == uid);
        return await q.CountAsync(ct);
    }
}
