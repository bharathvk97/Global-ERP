using GlobalErp.Domain.Common;

namespace GlobalErp.Domain.Security;

/// <summary>Persisted runtime configuration such as generated signing keys. Not shipped as source secrets.</summary>
public class RuntimeSetting : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
