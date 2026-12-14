namespace GlobalErp.Application.Abstractions;

/// <summary>Marker for application-layer documentation; concrete context lives in Infrastructure.</summary>
public interface IClock
{
    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
