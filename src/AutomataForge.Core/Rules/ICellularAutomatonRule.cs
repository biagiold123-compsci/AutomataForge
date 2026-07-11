namespace AutomataForge.Core.Rules;

/// <summary>
/// Strategy interface for a cellular-automaton (or agent-based) rule. Implementations are
/// discovered automatically at startup via reflection - see <see cref="RuleRegistry"/> -
/// so adding a new rule to the simulator never requires touching the UI layer.
/// </summary>
public interface ICellularAutomatonRule
{
    string Name { get; }

    string Description { get; }

    /// <summary>Maps each state this rule uses to the color it should render as.</summary>
    IReadOnlyDictionary<CellState, RgbColor> Palette { get; }

    /// <summary>Seeds a freshly created (or reset) grid with this rule's starting configuration.</summary>
    void Initialize(Grid<CellState> grid);

    /// <summary>
    /// Computes the next generation. Implementations should treat <paramref name="current"/>
    /// as read-only input and write results into <paramref name="next"/>, except for
    /// agent-based rules (e.g. Langton's Ant) which may mutate state directly and copy
    /// the baseline into <paramref name="next"/> themselves.
    /// </summary>
    void Advance(Grid<CellState> current, Grid<CellState> next);
}
