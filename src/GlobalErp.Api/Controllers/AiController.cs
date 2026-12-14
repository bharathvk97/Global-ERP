using GlobalErp.Application.Services.Ai;
using GlobalErp.Application.Services.Security;
using GlobalErp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlobalErp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiAgentService _ai;
    private readonly IUserInstructionService _instructions;
    private readonly ITenantContext _tenant;

    public AiController(IAiAgentService ai, IUserInstructionService instructions, ITenantContext tenant)
    {
        _ai = ai;
        _instructions = instructions;
        _tenant = tenant;
    }

    private (Guid OrgId, Guid? CompanyId, Guid? UserId) RequireTenant()
    {
        if (!_tenant.IsAuthenticated || _tenant.OrganizationId is null)
            throw new UnauthorizedAccessException("Authenticated tenant context required.");
        return (_tenant.OrganizationId.Value, _tenant.CompanyId, _tenant.UserId);
    }

    [HttpGet("agents")]
    public async Task<IActionResult> Agents([FromQuery] ModuleCode? module, CancellationToken ct)
    {
        var (orgId, companyId, _) = RequireTenant();
        return Ok(await _ai.ListAgentsAsync(orgId, companyId, module, ct));
    }

    [HttpPost("agents")]
    public async Task<IActionResult> UpsertAgent([FromBody] UpsertAiAgentRequest request, CancellationToken ct)
    {
        var (orgId, companyId, _) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId ??= companyId;
        return Ok(await _ai.UpsertAgentAsync(request, ct));
    }

    [HttpGet("recommendations")]
    public async Task<IActionResult> Recommendations([FromQuery] ModuleCode? module, CancellationToken ct)
    {
        var (orgId, companyId, _) = RequireTenant();
        return Ok(await _ai.ListRecommendationsAsync(orgId, companyId, module, ct));
    }

    [HttpPost("run")]
    public async Task<IActionResult> Run([FromBody] RunAiAgentRequest request, CancellationToken ct)
    {
        var (orgId, companyId, userId) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId ??= companyId;
        request.UserId ??= userId;
        return Ok(await _ai.RunModuleAgentAsync(request, ct));
    }

    [HttpPost("recommendations/{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] StatusRequest body, CancellationToken ct)
    {
        RequireTenant();
        await _ai.UpdateRecommendationStatusAsync(id, body.Status, ct);
        return Ok();
    }

    [HttpGet("instructions")]
    public async Task<IActionResult> Instructions([FromQuery] ModuleCode? module, CancellationToken ct)
    {
        var (orgId, companyId, userId) = RequireTenant();
        return Ok(await _instructions.ListAsync(orgId, companyId, module, userId, ct));
    }

    [HttpPost("instructions")]
    public async Task<IActionResult> UpsertInstruction([FromBody] UpsertUserInstructionRequest request, CancellationToken ct)
    {
        var (orgId, companyId, userId) = RequireTenant();
        request.OrganizationId = orgId;
        request.CompanyId ??= companyId;
        request.UserId ??= userId;
        return Ok(await _instructions.UpsertAsync(request, ct));
    }

    [HttpPost("instructions/{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateInstruction(Guid id, CancellationToken ct)
    {
        RequireTenant();
        await _instructions.DeactivateAsync(id, ct);
        return Ok();
    }
}

public record StatusRequest(string Status);
