using GlobalErp.Application.Services.Notifications;
using GlobalErp.Application.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlobalErp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notifications;
    private readonly ITenantContext _tenant;

    public NotificationsController(INotificationService notifications, ITenantContext tenant)
    {
        _notifications = notifications;
        _tenant = tenant;
    }

    private (Guid OrgId, Guid? CompanyId, Guid? UserId) RequireTenant()
    {
        if (!_tenant.IsAuthenticated || _tenant.OrganizationId is null)
            throw new UnauthorizedAccessException("Authenticated tenant context required.");
        return (_tenant.OrganizationId.Value, _tenant.CompanyId, _tenant.UserId);
    }

    [HttpGet("templates")]
    public async Task<IActionResult> Templates(CancellationToken ct)
    {
        var (orgId, companyId, _) = RequireTenant();
        return Ok(await _notifications.ListTemplatesAsync(orgId, companyId, ct));
    }

    [HttpPost("templates")]
    public async Task<IActionResult> UpsertTemplate([FromBody] UpsertNotificationTemplateRequest request, CancellationToken ct)
    {
        var (orgId, companyId, _) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId ??= companyId;
        return Ok(await _notifications.UpsertTemplateAsync(request, ct));
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] bool unreadOnly = false, CancellationToken ct = default)
    {
        var (orgId, companyId, userId) = RequireTenant();
        return Ok(await _notifications.ListMessagesAsync(orgId, companyId, userId, unreadOnly, ct));
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount(CancellationToken ct)
    {
        var (orgId, _, userId) = RequireTenant();
        return Ok(new { count = await _notifications.CountUnreadAsync(orgId, userId, ct) });
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendNotificationRequest request, CancellationToken ct)
    {
        var (orgId, companyId, userId) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId ??= companyId;
        request.UserId ??= userId;
        return Ok(await _notifications.SendAsync(request, ct));
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        RequireTenant();
        await _notifications.MarkReadAsync(id, ct);
        return Ok();
    }
}
