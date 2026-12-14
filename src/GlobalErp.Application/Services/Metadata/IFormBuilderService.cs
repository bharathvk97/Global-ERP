using GlobalErp.Application.DTOs.Metadata;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Application.Services.Metadata;

public interface IFormBuilderService
{
    Task<List<FormDefinitionDto>> ListFormsAsync(Guid organizationId, Guid? companyId, ModuleCode? module = null, CancellationToken ct = default);
    Task<FormDefinitionDto?> GetFormAsync(Guid formId, CancellationToken ct = default);
    Task<FormDefinitionDto?> GetFormByCodeAsync(Guid organizationId, Guid? companyId, string code, CancellationToken ct = default);
    Task<FormDefinitionDto> CreateFormAsync(UpsertFormRequest request, CancellationToken ct = default);
    Task<FormDefinitionDto> UpdateFormAsync(Guid formId, UpsertFormRequest request, CancellationToken ct = default);
    Task DeactivateFormAsync(Guid formId, CancellationToken ct = default);
    Task<FieldDefinitionDto> AddFieldAsync(UpsertFieldRequest request, CancellationToken ct = default);
    Task<FieldDefinitionDto> UpdateFieldAsync(Guid fieldId, UpsertFieldRequest request, CancellationToken ct = default);
    Task DeactivateFieldAsync(Guid fieldId, CancellationToken ct = default);
    Task ReorderFieldsAsync(ReorderFieldsRequest request, CancellationToken ct = default);
    Task<FormTabDto> AddTabAsync(Guid formId, string name, int sortOrder, CancellationToken ct = default);
    Task<FormSectionDto> AddSectionAsync(Guid tabId, string name, int sortOrder, int columns = 2, CancellationToken ct = default);
    Task SaveExtensionsAsync(SaveEntityExtensionsRequest request, CancellationToken ct = default);
    Task<List<ExtensionValueDto>> GetExtensionsAsync(string entityType, Guid entityId, CancellationToken ct = default);
    Task<List<string>> ValidateAgainstFormAsync(Guid formId, Dictionary<string, object?> values, CancellationToken ct = default);
}
