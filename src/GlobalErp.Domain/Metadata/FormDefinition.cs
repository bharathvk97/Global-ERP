using GlobalErp.Domain.Common;
using GlobalErp.Domain.Enums;

namespace GlobalErp.Domain.Metadata;

/// <summary>
/// Metadata-driven form definition. Changes apply at runtime without redeployment.
/// </summary>
public class FormDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ModuleCode Module { get; set; }
    public string EntityType { get; set; } = string.Empty; // e.g. Customer, SalesOrder, Patient
    public FormScope Scope { get; set; } = FormScope.Company;
    public IndustryCode? IndustryCode { get; set; }
    public bool IsActive { get; set; } = true;
    public int Version { get; set; } = 1;
    public string? LayoutJson { get; set; } // tabs/sections structure
    public ICollection<FieldDefinition> Fields { get; set; } = new List<FieldDefinition>();
    public ICollection<FormTab> Tabs { get; set; } = new List<FormTab>();
}

public class FormTab : BaseEntity
{
    public Guid FormDefinitionId { get; set; }
    public FormDefinition? FormDefinition { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<FormSection> Sections { get; set; } = new List<FormSection>();
}

public class FormSection : BaseEntity
{
    public Guid FormTabId { get; set; }
    public FormTab? FormTab { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int Columns { get; set; } = 2;
    public bool IsActive { get; set; } = true;
}

public class FieldDefinition : TenantEntity
{
    public Guid FormDefinitionId { get; set; }
    public FormDefinition? FormDefinition { get; set; }
    public Guid? FormSectionId { get; set; }
    public FormSection? FormSection { get; set; }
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
    public string? LookupDisplayField { get; set; }
    public string? CalculationExpression { get; set; }
    public string? DependsOnFieldKey { get; set; }
    public string? VisibilityConditionJson { get; set; }
    public string? ValidationRulesJson { get; set; }
    public int? MaxLength { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public string? AutoNumberPattern { get; set; }
    public bool IsCoreField { get; set; } // maps to relational column when true
    public string? CorePropertyName { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<FieldOption> Options { get; set; } = new List<FieldOption>();
}

public class FieldOption : BaseEntity
{
    public Guid FieldDefinitionId { get; set; }
    public FieldDefinition? FieldDefinition { get; set; }
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? ParentOptionValue { get; set; } // dependent dropdown
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class FieldValidationRule : TenantEntity
{
    public Guid FieldDefinitionId { get; set; }
    public FieldDefinition? FieldDefinition { get; set; }
    public string RuleType { get; set; } = string.Empty; // Regex, Range, RequiredIf, Unique, Custom
    public string? Expression { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Hybrid extension store: industry/company-specific field values for core entities.
/// Core relational tables hold shared attributes; this table holds configurable extras.
/// </summary>
public class EntityExtensionValue : TenantEntity
{
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public Guid FieldDefinitionId { get; set; }
    public FieldDefinition? FieldDefinition { get; set; }
    public string FieldKey { get; set; } = string.Empty;
    public string? ValueText { get; set; }
    public decimal? ValueNumber { get; set; }
    public DateTime? ValueDate { get; set; }
    public bool? ValueBool { get; set; }
    public string? ValueJson { get; set; }
}

public class ModuleDefinition : BaseEntity
{
    public ModuleCode Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCore { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CompanyModuleActivation : TenantEntity
{
    public ModuleCode ModuleCode { get; set; }
    public IndustryCode? IndustryCode { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public class NumberSequence : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public string? Suffix { get; set; }
    public long NextNumber { get; set; } = 1;
    public int Padding { get; set; } = 6;
    public string? ResetPolicy { get; set; } // Never, Yearly, Monthly
    public int? CurrentYear { get; set; }
    public int? CurrentMonth { get; set; }
}

public class TranslationEntry : BaseEntity
{
    public string LanguageCode { get; set; } = string.Empty;
    public string ResourceKey { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Context { get; set; }
}
