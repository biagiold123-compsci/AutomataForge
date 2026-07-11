using System.Reflection;

namespace AutomataForge.Core.Rules;

/// <summary>
/// Discovers every concrete <see cref="ICellularAutomatonRule"/> in this assembly via reflection.
/// Adding a new rule class with a parameterless constructor is enough for it to show up in the
/// app's rule picker - no registration boilerplate required.
/// </summary>
public static class RuleRegistry
{
    public static IReadOnlyList<ICellularAutomatonRule> DiscoverRules()
    {
        var ruleInterface = typeof(ICellularAutomatonRule);

        return Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => ruleInterface.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Where(t => t.GetConstructor(Type.EmptyTypes) is not null)
            .Select(t => (ICellularAutomatonRule)Activator.CreateInstance(t)!)
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
