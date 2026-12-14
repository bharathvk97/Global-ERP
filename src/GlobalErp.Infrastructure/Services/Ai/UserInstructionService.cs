using GlobalErp.Application.Services.Ai;
using GlobalErp.Domain.Ai;
using GlobalErp.Domain.Enums;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GlobalErp.Infrastructure.Services.Ai;

public class UserInstructionService : IUserInstructionService
{
    private readonly ErpDbContext _db;
    public UserInstructionService(ErpDbContext db) => _db = db;

    public async Task<IReadOnlyList<object>> ListAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, Guid? userId = null, CancellationToken ct = default)
    {
        var q = _db.UserInstructions.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && x.IsActive
                && (companyId == null || x.CompanyId == null || x.CompanyId == companyId));
        if (module is ModuleCode m) q = q.Where(x => x.Module == m);
        if (userId is Guid uid) q = q.Where(x => x.UserId == null || x.UserId == uid);
        return await q.OrderByDescending(x => x.Priority).ThenByDescending(x => x.CreatedAtUtc)
            .Select(x => (object)new
            {
                x.Id, Module = x.Module.ToString(), x.InstructionType, x.Title, x.Content, x.Tags,
                x.Priority, x.ApplyToAiAgents, x.LanguageCode, x.UserId, x.IsActive
            }).ToListAsync(ct);
    }

    public async Task<object> UpsertAsync(UpsertUserInstructionRequest request, CancellationToken ct = default)
    {
        UserInstruction entity;
        if (request.Id is Guid id)
        {
            entity = await _db.UserInstructions.FirstAsync(x => x.Id == id, ct);
            entity.Module = request.Module;
            entity.InstructionType = request.InstructionType;
            entity.Title = request.Title;
            entity.Content = request.Content;
            entity.Tags = request.Tags;
            entity.Priority = request.Priority;
            entity.IsActive = request.IsActive;
            entity.ApplyToAiAgents = request.ApplyToAiAgents;
            entity.LanguageCode = request.LanguageCode;
            entity.UserId = request.UserId;
            entity.CompanyId = request.CompanyId;
        }
        else
        {
            entity = new UserInstruction
            {
                OrganizationId = request.OrganizationId,
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                Module = request.Module,
                InstructionType = request.InstructionType,
                Title = request.Title,
                Content = request.Content,
                Tags = request.Tags,
                Priority = request.Priority,
                IsActive = request.IsActive,
                ApplyToAiAgents = request.ApplyToAiAgents,
                LanguageCode = request.LanguageCode,
                EffectiveFromUtc = DateTime.UtcNow
            };
            _db.UserInstructions.Add(entity);
        }
        await _db.SaveChangesAsync(ct);
        return new { entity.Id, entity.Title, Module = entity.Module.ToString() };
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.UserInstructions.FirstAsync(x => x.Id == id, ct);
        entity.IsActive = false;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<string>> GetActiveInstructionTextsForAiAsync(Guid organizationId, Guid? companyId, ModuleCode module, CancellationToken ct = default) =>
        await _db.UserInstructions.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId
                && x.IsActive && x.ApplyToAiAgents
                && x.Module == module
                && (companyId == null || x.CompanyId == null || x.CompanyId == companyId)
                && (x.EffectiveFromUtc == null || x.EffectiveFromUtc <= DateTime.UtcNow)
                && (x.EffectiveToUtc == null || x.EffectiveToUtc >= DateTime.UtcNow))
            .OrderByDescending(x => x.Priority)
            .Select(x => $"{x.Title}: {x.Content}")
            .ToListAsync(ct);
}
