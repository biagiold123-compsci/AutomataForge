using AutomataForge.Core.Neighborhoods;

namespace AutomataForge.Core.Rules;

/// <summary>
/// Three-state excitable automaton: Dead cells with exactly 2 firing neighbors ignite,
/// firing cells always decay to a "dying" afterglow, and dying cells always die.
/// </summary>
[RuleMetadata("Brian's Brain")]
public sealed class BriansBrainRule : ICellularAutomatonRule
{
    private static readonly MooreNeighborhood Neighborhood = new();

    public string Name => "Brian's Brain";
    public string Description => "Three-state excitable automaton that produces traveling sparks.";

    public IReadOnlyDictionary<CellState, RgbColor> Palette { get; } = new Dictionary<CellState, RgbColor>
    {
        [CellState.Dead] = new RgbColor(8, 9, 14),
        [CellState.Alive] = new RgbColor(255, 255, 255),
        [CellState.Dying] = new RgbColor(64, 96, 210),
    };

    public void Initialize(Grid<CellState> grid)
    {
        var rng = new Random();
        foreach (var (x, y, _) in grid.Enumerate())
        {
            grid[x, y] = rng.NextDouble() < 0.15 ? CellState.Alive : CellState.Dead;
        }
    }

    public void Advance(Grid<CellState> current, Grid<CellState> next)
    {
        Parallel.For(0, current.Height, y =>
        {
            for (int x = 0; x < current.Width; x++)
            {
                next[x, y] = current[x, y] switch
                {
                    CellState.Alive => CellState.Dying,
                    CellState.Dying => CellState.Dead,
                    _ => CountFiring(current, x, y) == 2 ? CellState.Alive : CellState.Dead,
                };
            }
        });
    }

    private static int CountFiring(Grid<CellState> grid, int x, int y)
    {
        int count = 0;
        foreach (var (dx, dy) in Neighborhood.Offsets)
        {
            if (grid[x + dx, y + dy] == CellState.Alive) count++;
        }
        return count;
    }
}
