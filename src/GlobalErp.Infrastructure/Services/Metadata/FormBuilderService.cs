using GlobalErp.Application.DTOs.Metadata;
using GlobalErp.Domain.Enums;
using GlobalErp.Domain.Metadata;
using GlobalErp.Application.Services.Metadata;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GlobalErp.Infrastructure.Services.Metadata;

public class FormBuilderService : IFormBuilderService
{
    private readonly ErpDbContext _db;

    public FormBuilderService(ErpDbContext db) => _db = db;

    public async Task<List<FormDefinitionDto>> ListFormsAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, CancellationToken ct = default)
    {
        var q = _db.FormDefinitions.AsNoTracking()
            .Include(f => f.Tabs).ThenInclude(t => t.Sections)
            .Include(f => f.Fields).ThenInclude(f => f.Options)
            .Where(f => f.OrganizationId == organizationId && !f.IsDeleted && f.IsActive);

        if (companyId.HasValue)
            q = q.Where(f => f.CompanyId == null || f.CompanyId == companyId);

        if (module.HasValue)
            q = q.Where(f => f.Module == module);

        var list = await q.OrderBy(f => f.Name).ToListAsync(ct);
        return list.Select(MapForm).ToList();
    }

    public async Task<FormDefinitionDto?> GetFormAsync(Guid formId, CancellationToken ct = default)
    {
        var form = await LoadForm(formId, ct);
        return form is null ? null : MapForm(form);
    }

    public async Task<FormDefinitionDto?> GetFormByCodeAsync(Guid organizationId, Guid? companyId, string code, CancellationToken ct = default)
    {
        var form = await _db.FormDefinitions.AsNoTracking()
            .Include(f => f.Tabs).ThenInclude(t => t.Sections)
            .Include(f => f.Fields).ThenInclude(f => f.Options)
            .Where(f => f.OrganizationId == organizationId && f.Code == code && f.IsActive && !f.IsDeleted)
            .Where(f => companyId == null || f.CompanyId == null || f.CompanyId == companyId)
            .OrderByDescending(f => f.CompanyId.HasValue)
            .ThenByDescending(f => f.Version)
            .FirstOrDefaultAsync(ct);
        return form is null ? null : MapForm(form);
    }

    public async Task<FormDefinitionDto> CreateFormAsync(UpsertFormRequest request, CancellationToken ct = default)
    {
        var form = new FormDefinition
        {
            OrganizationId = request.OrganizationId,
            CompanyId = request.CompanyId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            Module = request.Module,
            EntityType = request.EntityType,
            Scope = request.Scope,
            IndustryCode = request.IndustryCode,
            IsActive = true,
            Version = 1
        };
        _db.FormDefinitions.Add(form);
        await _db.SaveChangesAsync(ct);
        return (await GetFormAsync(form.Id, ct))!;
    }

    public async Task<FormDefinitionDto> UpdateFormAsync(Guid formId, UpsertFormRequest request, CancellationToken ct = default)
    {
        var form = await _db.FormDefinitions.FirstOrDefaultAsync(f => f.Id == formId, ct)
            ?? throw new InvalidOperationException("Form not found");
        form.Name = request.Name;
        form.Description = request.Description;
        form.Module = request.Module;
        form.EntityType = request.EntityType;
        form.Scope = request.Scope;
        form.IndustryCode = request.IndustryCode;
        form.Version += 1;
        await _db.SaveChangesAsync(ct);
        return (await GetFormAsync(form.Id, ct))!;
    }

    public async Task DeactivateFormAsync(Guid formId, CancellationToken ct = default)
    {
        var form = await _db.FormDefinitions.FirstOrDefaultAsync(f => f.Id == formId, ct)
            ?? throw new InvalidOperationException("Form not found");
        form.IsActive = false;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<FieldDefinitionDto> AddFieldAsync(UpsertFieldRequest request, CancellationToken ct = default)
    {
        var form = await _db.FormDefinitions.FirstOrDefaultAsync(f => f.Id == request.FormDefinitionId, ct)
            ?? throw new InvalidOperationException("Form not found");
        var field = MapToEntity(request);
        field.OrganizationId = form.OrganizationId;
        field.CompanyId = form.CompanyId;
        _db.FieldDefinitions.Add(field);
        if (request.Options is { Count: > 0 })
        {
            foreach (var opt in request.Options)
            {
                field.Options.Add(new FieldOption
                {
                    Value = opt.Value,
                    Label = opt.Label,
                    ParentOptionValue = opt.ParentOptionValue,
                    SortOrder = opt.SortOrder,
                    IsActive = true
                });
            }
        }
        await _db.SaveChangesAsync(ct);
        return MapField(field);
    }

    public async Task<FieldDefinitionDto> UpdateFieldAsync(Guid fieldId, UpsertFieldRequest request, CancellationToken ct = default)
    {
        var field = await _db.FieldDefinitions.Include(f => f.Options).FirstOrDefaultAsync(f => f.Id == fieldId, ct)
            ?? throw new InvalidOperationException("Field not found");

        field.FormSectionId = request.FormSectionId;
        field.Label = request.Label;
        field.Placeholder = request.Placeholder;
        field.HelpText = request.HelpText;
        field.DataType = request.DataType;
        field.IsRequired = request.IsRequired;
        field.IsReadOnly = request.IsReadOnly;
        field.IsVisible = request.IsVisible;
        field.IsSearchable = request.IsSearchable;
        field.IsFilterable = request.IsFilterable;
        field.ShowInList = request.ShowInList;
        field.SortOrder = request.SortOrder;
        field.ListColumnOrder = request.ListColumnOrder;
        field.DefaultValue = request.DefaultValue;
        field.LookupEntity = request.LookupEntity;
        field.CalculationExpression = request.CalculationExpression;
        field.DependsOnFieldKey = request.DependsOnFieldKey;
        field.VisibilityConditionJson = request.VisibilityConditionJson;
        field.ValidationRulesJson = request.ValidationRulesJson;
        field.IsCoreField = request.IsCoreField;
        field.CorePropertyName = request.CorePropertyName;

        if (request.Options is not null)
        {
            _db.FieldOptions.RemoveRange(field.Options);
            field.Options.Clear();
            foreach (var opt in request.Options)
            {
                field.Options.Add(new FieldOption
                {
                    Value = opt.Value,
                    Label = opt.Label,
                    ParentOptionValue = opt.ParentOptionValue,
                    SortOrder = opt.SortOrder,
                    IsActive = opt.IsActive
                });
            }
        }

        await _db.SaveChangesAsync(ct);
        return MapField(field);
    }

    public async Task DeactivateFieldAsync(Guid fieldId, CancellationToken ct = default)
    {
        var field = await _db.FieldDefinitions.FirstOrDefaultAsync(f => f.Id == fieldId, ct)
            ?? throw new InvalidOperationException("Field not found");
        field.IsActive = false;
        field.IsVisible = false;
        await _db.SaveChangesAsync(ct);
    }

    public async Task ReorderFieldsAsync(ReorderFieldsRequest request, CancellationToken ct = default)
    {
        var fields = await _db.FieldDefinitions.Where(f => f.FormDefinitionId == request.FormDefinitionId).ToListAsync(ct);
        for (var i = 0; i < request.FieldIdsInOrder.Count; i++)
        {
            var field = fields.FirstOrDefault(f => f.Id == request.FieldIdsInOrder[i]);
            if (field is not null) field.SortOrder = i + 1;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<FormTabDto> AddTabAsync(Guid formId, string name, int sortOrder, CancellationToken ct = default)
    {
        var tab = new FormTab { FormDefinitionId = formId, Name = name, SortOrder = sortOrder };
        _db.FormTabs.Add(tab);
        await _db.SaveChangesAsync(ct);
        return new FormTabDto(tab.Id, tab.Name, tab.SortOrder, new());
    }

    public async Task<FormSectionDto> AddSectionAsync(Guid tabId, string name, int sortOrder, int columns = 2, CancellationToken ct = default)
    {
        var section = new FormSection { FormTabId = tabId, Name = name, SortOrder = sortOrder, Columns = columns };
        _db.FormSections.Add(section);
        await _db.SaveChangesAsync(ct);
        return new FormSectionDto(section.Id, section.Name, section.SortOrder, section.Columns);
    }

    public async Task SaveExtensionsAsync(SaveEntityExtensionsRequest request, CancellationToken ct = default)
    {
        var existing = await _db.EntityExtensionValues
            .Where(x => x.EntityType == request.EntityType && x.EntityId == request.EntityId)
            .ToListAsync(ct);

        foreach (var value in request.Values)
        {
            var row = existing.FirstOrDefault(x => x.FieldKey == value.FieldKey);
            if (row is null)
            {
                row = new EntityExtensionValue
                {
                    OrganizationId = request.OrganizationId,
                    CompanyId = request.CompanyId,
                    EntityType = request.EntityType,
                    EntityId = request.EntityId,
                    FieldKey = value.FieldKey
                };
                _db.EntityExtensionValues.Add(row);
            }
            row.ValueText = value.ValueText;
            row.ValueNumber = value.ValueNumber;
            row.ValueDate = value.ValueDate;
            row.ValueBool = value.ValueBool;
            row.ValueJson = value.ValueJson;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<ExtensionValueDto>> GetExtensionsAsync(string entityType, Guid entityId, CancellationToken ct = default)
    {
        return await _db.EntityExtensionValues.AsNoTracking()
            .Where(x => x.EntityType == entityType && x.EntityId == entityId)
            .Select(x => new ExtensionValueDto
            {
                FieldKey = x.FieldKey,
                ValueText = x.ValueText,
                ValueNumber = x.ValueNumber,
                ValueDate = x.ValueDate,
                ValueBool = x.ValueBool,
                ValueJson = x.ValueJson
            }).ToListAsync(ct);
    }

    public async Task<List<string>> ValidateAgainstFormAsync(Guid formId, Dictionary<string, object?> values, CancellationToken ct = default)
    {
        var errors = new List<string>();
        var fields = await _db.FieldDefinitions.AsNoTracking()
            .Where(f => f.FormDefinitionId == formId && f.IsActive)
            .ToListAsync(ct);

        foreach (var field in fields.Where(f => f.IsRequired && f.IsVisible))
        {
            values.TryGetValue(field.FieldKey, out var val);
            if (val is null || (val is string s && string.IsNullOrWhiteSpace(s)))
                errors.Add($"{field.Label} is required.");
        }

        foreach (var field in fields)
        {
            if (!values.TryGetValue(field.FieldKey, out var val) || val is null) continue;
            if (field.DataType == FieldDataType.Email && val is string email && !email.Contains('@'))
                errors.Add($"{field.Label} must be a valid email.");
            if (field.DataType is FieldDataType.Number or FieldDataType.Decimal or FieldDataType.Currency or FieldDataType.Percentage
                && !decimal.TryParse(val.ToString(), out _))
                errors.Add($"{field.Label} must be numeric.");
        }
        return errors;
    }

    private async Task<FormDefinition?> LoadForm(Guid formId, CancellationToken ct) =>
        await _db.FormDefinitions.AsNoTracking()
            .Include(f => f.Tabs).ThenInclude(t => t.Sections)
            .Include(f => f.Fields).ThenInclude(f => f.Options)
            .FirstOrDefaultAsync(f => f.Id == formId, ct);

    private static FieldDefinition MapToEntity(UpsertFieldRequest request) => new()
    {
        FormDefinitionId = request.FormDefinitionId,
        FormSectionId = request.FormSectionId,
        FieldKey = request.FieldKey,
        Label = request.Label,
        Placeholder = request.Placeholder,
        HelpText = request.HelpText,
        DataType = request.DataType,
        IsRequired = request.IsRequired,
        IsReadOnly = request.IsReadOnly,
        IsVisible = request.IsVisible,
        IsSearchable = request.IsSearchable,
        IsFilterable = request.IsFilterable,
        ShowInList = request.ShowInList,
        SortOrder = request.SortOrder,
        ListColumnOrder = request.ListColumnOrder,
        DefaultValue = request.DefaultValue,
        LookupEntity = request.LookupEntity,
        CalculationExpression = request.CalculationExpression,
        DependsOnFieldKey = request.DependsOnFieldKey,
        VisibilityConditionJson = request.VisibilityConditionJson,
        ValidationRulesJson = request.ValidationRulesJson,
        IsCoreField = request.IsCoreField,
        CorePropertyName = request.CorePropertyName,
        IsActive = true,
        OrganizationId = Guid.Empty
    };

    private static FormDefinitionDto MapForm(FormDefinition f) => new(
        f.Id, f.Code, f.Name, f.Description, f.Module, f.EntityType, f.Scope, f.IndustryCode, f.IsActive, f.Version,
        f.Tabs.OrderBy(t => t.SortOrder).Select(t => new FormTabDto(
            t.Id, t.Name, t.SortOrder,
            t.Sections.OrderBy(s => s.SortOrder).Select(s => new FormSectionDto(s.Id, s.Name, s.SortOrder, s.Columns)).ToList()
        )).ToList(),
        f.Fields.Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(MapField).ToList());

    private static FieldDefinitionDto MapField(FieldDefinition f) => new(
        f.Id, f.FormDefinitionId, f.FormSectionId, f.FieldKey, f.Label, f.Placeholder, f.HelpText, f.DataType,
        f.IsRequired, f.IsReadOnly, f.IsVisible, f.IsSearchable, f.IsFilterable, f.ShowInList, f.SortOrder,
        f.ListColumnOrder, f.DefaultValue, f.LookupEntity, f.CalculationExpression, f.DependsOnFieldKey,
        f.VisibilityConditionJson, f.ValidationRulesJson, f.IsCoreField, f.CorePropertyName, f.IsActive,
        f.Options.Where(o => o.IsActive).OrderBy(o => o.SortOrder)
            .Select(o => new FieldOptionDto(o.Id, o.Value, o.Label, o.ParentOptionValue, o.SortOrder, o.IsActive)).ToList());
}
