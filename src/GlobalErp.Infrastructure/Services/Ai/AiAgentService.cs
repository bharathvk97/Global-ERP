using GlobalErp.Application.Services.Ai;
using GlobalErp.Application.Services.Notifications;
using GlobalErp.Domain.Ai;
using GlobalErp.Domain.Enums;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GlobalErp.Infrastructure.Services.Ai;

public class AiAgentService : IAiAgentService
{
    private readonly ErpDbContext _db;
    private readonly IUserInstructionService _instructions;
    private readonly INotificationService _notifications;

    public AiAgentService(ErpDbContext db, IUserInstructionService instructions, INotificationService notifications)
    {
        _db = db;
        _instructions = instructions;
        _notifications = notifications;
    }

    public async Task<IReadOnlyList<object>> ListAgentsAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, CancellationToken ct = default)
    {
        var q = _db.AiAgentDefinitions.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && x.IsActive
                && (companyId == null || x.CompanyId == null || x.CompanyId == companyId));
        if (module is ModuleCode m)
        {
            var scope = m.ToString();
            q = q.Where(x => x.ModuleScope == null || x.ModuleScope == scope || x.ModuleScope == "All");
        }
        return await q.OrderBy(x => x.ModuleScope).ThenBy(x => x.Name)
            .Select(x => (object)new { x.Id, x.Code, x.Name, x.Purpose, x.ModuleScope, x.RequiresHumanApproval, x.IsActive, x.ConfigurationJson })
            .ToListAsync(ct);
    }

    public async Task<object> UpsertAgentAsync(UpsertAiAgentRequest request, CancellationToken ct = default)
    {
        AiAgentDefinition entity;
        if (request.Id is Guid id)
        {
            entity = await _db.AiAgentDefinitions.FirstAsync(x => x.Id == id, ct);
            entity.Code = request.Code;
            entity.Name = request.Name;
            entity.Purpose = request.Purpose;
            entity.ModuleScope = request.ModuleScope;
            entity.ConfigurationJson = request.ConfigurationJson;
            entity.IsActive = request.IsActive;
            entity.RequiresHumanApproval = request.RequiresHumanApproval;
            entity.CompanyId = request.CompanyId;
        }
        else
        {
            entity = new AiAgentDefinition
            {
                OrganizationId = request.OrganizationId,
                CompanyId = request.CompanyId,
                Code = request.Code,
                Name = request.Name,
                Purpose = request.Purpose,
                ModuleScope = request.ModuleScope,
                ConfigurationJson = request.ConfigurationJson,
                IsActive = request.IsActive,
                RequiresHumanApproval = request.RequiresHumanApproval
            };
            _db.AiAgentDefinitions.Add(entity);
        }
        await _db.SaveChangesAsync(ct);
        return new { entity.Id, entity.Code, entity.Name };
    }

    public async Task<IReadOnlyList<object>> ListRecommendationsAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, CancellationToken ct = default)
    {
        var q = _db.AiRecommendations.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId
                && (companyId == null || x.CompanyId == null || x.CompanyId == companyId));
        if (module is ModuleCode m)
            q = q.Where(x => x.Category == m.ToString() || x.RelatedEntityType == m.ToString());
        return await q.OrderByDescending(x => x.CreatedAtUtc).Take(50)
            .Select(x => (object)new { x.Id, x.Category, x.Title, x.Details, x.Confidence, x.Status, x.RelatedEntityType, x.RelatedEntityId, x.AgentId })
            .ToListAsync(ct);
    }

    public async Task<object> RunModuleAgentAsync(RunAiAgentRequest request, CancellationToken ct = default)
    {
        var moduleName = request.Module.ToString();
        var agent = await _db.AiAgentDefinitions
            .Where(x => x.OrganizationId == request.OrganizationId && x.IsActive
                && (request.CompanyId == null || x.CompanyId == null || x.CompanyId == request.CompanyId)
                && (x.ModuleScope == moduleName || x.ModuleScope == "All" || x.ModuleScope == null))
            .OrderByDescending(x => x.ModuleScope == moduleName)
            .FirstOrDefaultAsync(ct);

        if (agent is null && !string.IsNullOrWhiteSpace(request.AgentCode))
        {
            agent = await _db.AiAgentDefinitions.FirstOrDefaultAsync(x =>
                x.OrganizationId == request.OrganizationId && x.Code == request.AgentCode, ct);
        }

        var instructionTexts = await _instructions.GetActiveInstructionTextsForAiAsync(
            request.OrganizationId, request.CompanyId, request.Module, ct);

        var insights = await BuildHeuristicInsightsAsync(request.OrganizationId, request.CompanyId, request.Module, ct);
        var title = $"{moduleName} AI insight";
        var details = string.Join("\n",
            new[]
            {
                agent is null ? $"No dedicated agent configured for {moduleName}; using platform heuristics." : $"Agent: {agent.Name} ({agent.Purpose})",
                string.IsNullOrWhiteSpace(request.UserPrompt) ? null : $"User prompt: {request.UserPrompt}",
                instructionTexts.Count == 0 ? "No stored user instructions for this module." : "Applied user instructions:\n- " + string.Join("\n- ", instructionTexts.Take(5)),
                "Recommendations:",
                insights
            }.Where(s => !string.IsNullOrWhiteSpace(s))!);

        var recommendation = new AiRecommendation
        {
            OrganizationId = request.OrganizationId,
            CompanyId = request.CompanyId,
            AgentId = agent?.Id,
            Category = moduleName,
            Title = title,
            Details = details,
            Confidence = agent is null ? 0.55m : 0.78m,
            Status = agent?.RequiresHumanApproval == false ? "Accepted" : "Open",
            RelatedEntityType = moduleName
        };
        _db.AiRecommendations.Add(recommendation);
        await _db.SaveChangesAsync(ct);

        await _notifications.SendAsync(new SendNotificationRequest
        {
            OrganizationId = request.OrganizationId,
            CompanyId = request.CompanyId,
            UserId = request.UserId,
            Channel = NotificationChannel.InApp,
            Module = request.Module,
            Subject = $"AI: {title}",
            Body = details.Length > 500 ? details[..500] + "…" : details,
            Severity = "Info",
            RelatedEntityType = "AiRecommendation",
            RelatedEntityId = recommendation.Id
        }, ct);

        return new
        {
            recommendation.Id,
            AgentId = agent?.Id,
            AgentCode = agent?.Code,
            recommendation.Title,
            recommendation.Details,
            recommendation.Confidence,
            recommendation.Status,
            InstructionsApplied = instructionTexts.Count
        };
    }

    public async Task UpdateRecommendationStatusAsync(Guid recommendationId, string status, CancellationToken ct = default)
    {
        var rec = await _db.AiRecommendations.FirstAsync(x => x.Id == recommendationId, ct);
        rec.Status = status;
        await _db.SaveChangesAsync(ct);
    }

    private async Task<string> BuildHeuristicInsightsAsync(Guid organizationId, Guid? companyId, ModuleCode module, CancellationToken ct)
    {
        return module switch
        {
            ModuleCode.CRM => $"Active customers: {await _db.Customers.CountAsync(x => x.OrganizationId == organizationId && !x.IsDeleted, ct)}. Open leads: {await _db.Leads.CountAsync(x => x.OrganizationId == organizationId && x.Status != LeadStatus.Won && x.Status != LeadStatus.Lost, ct)}. Prioritize overdue follow-ups and credit-limit breaches.",
            ModuleCode.Inventory => $"Items: {await _db.Items.CountAsync(x => x.OrganizationId == organizationId && !x.IsDeleted, ct)}. Review reorder levels and negative/low stock balances.",
            ModuleCode.Procurement => $"Open POs: {await _db.PurchaseOrders.CountAsync(x => x.OrganizationId == organizationId && x.Status != DocumentStatus.Closed && x.Status != DocumentStatus.Cancelled, ct)}. Suggest consolidating supplier orders and matching GRNs.",
            ModuleCode.Sales => $"Open sales orders: {await _db.SalesOrders.CountAsync(x => x.OrganizationId == organizationId && x.Status != DocumentStatus.Closed && x.Status != DocumentStatus.Cancelled, ct)}. Flag delayed fulfillments and margin exceptions.",
            ModuleCode.HR => $"Employees: {await _db.Employees.CountAsync(x => x.OrganizationId == organizationId && !x.IsDeleted, ct)}. Check pending leave and unprocessed claims.",
            ModuleCode.Finance => $"Journals: {await _db.JournalEntries.CountAsync(x => x.OrganizationId == organizationId, ct)}. COA accounts: {await _db.ChartOfAccounts.CountAsync(x => x.OrganizationId == organizationId, ct)}. Recommend period close checklist.",
            ModuleCode.Production => $"BOMs: {await _db.BillsOfMaterials.CountAsync(x => x.OrganizationId == organizationId, ct)}. Batches: {await _db.ProductionBatches.CountAsync(x => x.OrganizationId == organizationId, ct)}. Watch yield variance and wastage.",
            ModuleCode.WMS => $"Open WMS tasks: {await _db.WmsTasks.CountAsync(x => x.OrganizationId == organizationId && x.Status != DocumentStatus.Closed && x.Status != DocumentStatus.Cancelled, ct)}. Optimize put-away and picking waves.",
            ModuleCode.Budget => await BudgetInsightAsync(organizationId, ct),
            ModuleCode.Tax => $"Tax codes: {await _db.TaxCodes.CountAsync(x => x.OrganizationId == organizationId, ct)}. Validate e-invoice and e-way readiness for active countries.",
            _ => $"Module {module} scanned. Combine company user instructions with operational KPIs for actionable next steps."
        };
    }

    private async Task<string> BudgetInsightAsync(Guid organizationId, CancellationToken ct)
    {
        var plans = await _db.BudgetPlans.CountAsync(x => x.OrganizationId == organizationId, ct);
        var openAlerts = await _db.ManagementAlerts.CountAsync(x => x.OrganizationId == organizationId && x.Status == "Open", ct);
        return $"Budget plans: {plans}. Open management alerts: {openAlerts}.";
    }
}
