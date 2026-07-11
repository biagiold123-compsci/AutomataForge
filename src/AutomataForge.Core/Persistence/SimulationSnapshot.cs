namespace AutomataForge.Core.Persistence;

/// <summary>JSON-serializable metadata stored alongside the packed grid bytes in a save file.</summary>
public sealed class SimulationSnapshot
{
    public string RuleName { get; init; } = string.Empty;
    public int Width { get; init; }
    public int Height { get; init; }
    public long Generation { get; init; }
    public DateTimeOffset SavedAtUtc { get; init; }
}
