namespace AutomataForge.Core.Rules;

/// <summary>Marks a rule implementation with display metadata used by <see cref="RuleRegistry"/>.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class RuleMetadataAttribute : Attribute
{
    public string DisplayName { get; }

    public RuleMetadataAttribute(string displayName) => DisplayName = displayName;
}
