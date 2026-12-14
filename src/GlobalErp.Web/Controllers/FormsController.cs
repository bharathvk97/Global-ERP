using GlobalErp.Application.DTOs.Metadata;
using GlobalErp.Application.Services.Metadata;
using GlobalErp.Application.Services.Security;
using GlobalErp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlobalErp.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class FormsController : ControllerBase
{
    private readonly IFormBuilderService _forms;
    private readonly ITenantContext _tenant;

    public FormsController(IFormBuilderService forms, ITenantContext tenant)
    {
        _forms = forms;
        _tenant = tenant;
    }

    private (Guid OrgId, Guid? CompanyId) RequireTenant()
    {
        if (!_tenant.IsAuthenticated || _tenant.OrganizationId is null)
            throw new UnauthorizedAccessException("Authenticated tenant context required.");
        return (_tenant.OrganizationId.Value, _tenant.CompanyId);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ModuleCode? module, CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _forms.ListFormsAsync(orgId, companyId, module, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        RequireTenant();
        var form = await _forms.GetFormAsync(id, ct);
        if (form is null) return NotFound();
        // Scope check via reload with tenant filter
        var (orgId, companyId) = RequireTenant();
        var allowed = await _forms.GetFormByCodeAsync(orgId, companyId, form.Code, ct);
        return allowed is null || allowed.Id != form.Id ? Forbid() : Ok(form);
    }

    [HttpGet("by-code")]
    public async Task<IActionResult> GetByCode([FromQuery] string code, CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        var form = await _forms.GetFormByCodeAsync(orgId, companyId, code, ct);
        return form is null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertFormRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId = companyId;
        return Ok(await _forms.CreateFormAsync(request, ct));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpsertFormRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId = companyId;
        return Ok(await _forms.UpdateFormAsync(id, request, ct));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        RequireTenant();
        await _forms.DeactivateFormAsync(id, ct);
        return NoContent();
    }

    [HttpPost("fields")]
    public async Task<IActionResult> AddField([FromBody] UpsertFieldRequest request, CancellationToken ct)
    {
        RequireTenant();
        return Ok(await _forms.AddFieldAsync(request, ct));
    }

    [HttpPut("fields/{fieldId:guid}")]
    public async Task<IActionResult> UpdateField(Guid fieldId, [FromBody] UpsertFieldRequest request, CancellationToken ct)
    {
        RequireTenant();
        return Ok(await _forms.UpdateFieldAsync(fieldId, request, ct));
    }

    [HttpDelete("fields/{fieldId:guid}")]
    public async Task<IActionResult> DeactivateField(Guid fieldId, CancellationToken ct)
    {
        RequireTenant();
        await _forms.DeactivateFieldAsync(fieldId, ct);
        return NoContent();
    }

    [HttpPost("fields/reorder")]
    public async Task<IActionResult> Reorder([FromBody] ReorderFieldsRequest request, CancellationToken ct)
    {
        RequireTenant();
        await _forms.ReorderFieldsAsync(request, ct);
        return NoContent();
    }

    [HttpPost("{formId:guid}/tabs")]
    public async Task<IActionResult> AddTab(Guid formId, [FromQuery] string name, [FromQuery] int sortOrder = 1, CancellationToken ct = default)
    {
        RequireTenant();
        return Ok(await _forms.AddTabAsync(formId, name, sortOrder, ct));
    }

    [HttpPost("tabs/{tabId:guid}/sections")]
    public async Task<IActionResult> AddSection(Guid tabId, [FromQuery] string name, [FromQuery] int sortOrder = 1, [FromQuery] int columns = 2, CancellationToken ct = default)
    {
        RequireTenant();
        return Ok(await _forms.AddSectionAsync(tabId, name, sortOrder, columns, ct));
    }

    [HttpPost("extensions")]
    public async Task<IActionResult> SaveExtensions([FromBody] SaveEntityExtensionsRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId = companyId;
        await _forms.SaveExtensionsAsync(request, ct);
        return NoContent();
    }

    [HttpGet("extensions")]
    public async Task<IActionResult> GetExtensions([FromQuery] string entityType, [FromQuery] Guid entityId, CancellationToken ct)
    {
        RequireTenant();
        return Ok(await _forms.GetExtensionsAsync(entityType, entityId, ct));
    }

    [HttpPost("{formId:guid}/validate")]
    public async Task<IActionResult> Validate(Guid formId, [FromBody] Dictionary<string, object?> values, CancellationToken ct)
    {
        RequireTenant();
        return Ok(await _forms.ValidateAgainstFormAsync(formId, values, ct));
    }
}
