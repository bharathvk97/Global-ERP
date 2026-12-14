using GlobalErp.Domain.Enums;

namespace GlobalErp.Application.DTOs.Metadata;

public record FormDefinitionDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    ModuleCode Module,
    string EntityType,
    FormScope Scope,
    IndustryCode? IndustryCode,
    bool IsActive,
    int Version,
    List<FormTabDto> Tabs,
    List<FieldDefinitionDto> Fields);

public record FormTabDto(Guid Id, string Name, int SortOrder, List<FormSectionDto> Sections);
public record FormSectionDto(Guid Id, string Name, int SortOrder, int Columns);

public record FieldDefinitionDto(
    Guid Id,
    Guid FormDefinitionId,
    Guid? FormSectionId,
    string FieldKey,
    string Label,
    string? Placeholder,
    string? HelpText,
    FieldDataType DataType,
    bool IsRequired,
    bool IsReadOnly,
    bool IsVisible,
    bool IsSearchable,
    bool IsFilterable,
    bool ShowInList,
    int SortOrder,
    int? ListColumnOrder,
    string? DefaultValue,
    string? LookupEntity,
    string? CalculationExpression,
    string? DependsOnFieldKey,
    string? VisibilityConditionJson,
    string? ValidationRulesJson,
    bool IsCoreField,
    string? CorePropertyName,
    bool IsActive,
    List<FieldOptionDto> Options);

public record FieldOptionDto(Guid Id, string Value, string Label, string? ParentOptionValue, int SortOrder, bool IsActive);

public class UpsertFormRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ModuleCode Module { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public FormScope Scope { get; set; } = FormScope.Company;
    public IndustryCode? IndustryCode { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
}

public class UpsertFieldRequest
{
    public Guid FormDefinitionId { get; set; }
    public Guid? FormSectionId { get; set; }
    public string FieldKey { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Placeholder { get; set; }
    public string? HelpText { get; set; }
    public FieldDataType DataType { get; set; } = FieldDataType.Text;
    public bool IsRequired { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsSearchable { get; set; }
    public bool IsFilterable { get; set; }
    public bool ShowInList { get; set; }
    public int SortOrder { get; set; }
    public int? ListColumnOrder { get; set; }
    public string? DefaultValue { get; set; }
    public string? LookupEntity { get; set; }
    public string? CalculationExpression { get; set; }
    public string? DependsOnFieldKey { get; set; }
    public string? VisibilityConditionJson { get; set; }
    public string? ValidationRulesJson { get; set; }
    public bool IsCoreField { get; set; }
    public string? CorePropertyName { get; set; }
    public List<FieldOptionDto>? Options { get; set; }
}

public class ReorderFieldsRequest
{
    public Guid FormDefinitionId { get; set; }
    public List<Guid> FieldIdsInOrder { get; set; } = new();
}

public class ExtensionValueDto
{
    public string FieldKey { get; set; } = string.Empty;
    public string? ValueText { get; set; }
    public decimal? ValueNumber { get; set; }
    public DateTime? ValueDate { get; set; }
    public bool? ValueBool { get; set; }
    public string? ValueJson { get; set; }
}

public class SaveEntityExtensionsRequest
{
    public Guid OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public List<ExtensionValueDto> Values { get; set; } = new();
}
