using AutomataForge.Core.Rules;

namespace AutomataForge.Core;

/// <summary>
/// Owns the live grid and the currently active rule, and drives generation stepping using
/// double-buffering (current/next swap) so rules never read from a partially-updated grid.
/// </summary>
public sealed class SimulationEngine
{
    private Grid<CellState> _current;
    private Grid<CellState> _next;

    public int Width { get; }
    public int Height { get; }
    public long Generation { get; private set; }
    public ICellularAutomatonRule Rule { get; private set; }

    /// <summary>Raised after generation state changes (step, reset, clear, rule switch, load).</summary>
    public event EventHandler? StateChanged;

    public SimulationEngine(int width, int height, ICellularAutomatonRule initialRule)
    {
        Width = width;
        Height = height;
        Rule = initialRule ?? throw new ArgumentNullException(nameof(initialRule));

        _current = new Grid<CellState>(width, height);
        _next = new Grid<CellState>(width, height);
        Rule.Initialize(_current);
    }

    public Grid<CellState> CurrentGrid => _current;

    public CellState this[int x, int y]
    {
        get => _current[x, y];
        set => _current[x, y] = value;
    }

    public void SwitchRule(ICellularAutomatonRule rule)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Generation = 0;
        Rule.Initialize(_current);
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Reset()
    {
        Generation = 0;
        Rule.Initialize(_current);
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        Generation = 0;
        foreach (var (x, y, _) in _current.Enumerate())
        {
            _current[x, y] = CellState.Dead;
        }
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Step()
    {
        Rule.Advance(_current, _next);
        (_current, _next) = (_next, _current);
        Generation++;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Used only by <see cref="Persistence.SimulationSerializer"/> when restoring a save file.</summary>
    internal void RestoreGeneration(long generation) => Generation = generation;
}
