using AutomataForge.Core.Neighborhoods;

namespace AutomataForge.Core.Rules;

/// <summary>
/// Wireworld: a four-state automaton capable of simulating digital logic circuits.
/// Conductor cells ignite into an electron head when exactly 1 or 2 neighbors are heads;
/// heads decay into tails, tails decay back into conductor.
/// </summary>
[RuleMetadata("Wireworld")]
public sealed class WireworldRule : ICellularAutomatonRule
{
    private static readonly MooreNeighborhood Neighborhood = new();

    public string Name => "Wireworld";
    public string Description => "Digital logic circuit simulator - draw conductor paths and inject electrons.";

    public IReadOnlyDictionary<CellState, RgbColor> Palette { get; } = new Dictionary<CellState, RgbColor>
    {
        [CellState.Dead] = new RgbColor(0, 0, 0),
        [CellState.Conductor] = new RgbColor(255, 180, 40),
        [CellState.ElectronHead] = new RgbColor(90, 170, 255),
        [CellState.ElectronTail] = new RgbColor(210, 30, 30),
    };

    public void Initialize(Grid<CellState> grid)
    {
        // Wireworld circuits are hand-drawn by the user, so we start from a blank canvas
        // rather than randomizing (a random Wireworld board is just noise).
        foreach (var (x, y, _) in grid.Enumerate())
        {
            grid[x, y] = CellState.Dead;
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
                    CellState.Dead => CellState.Dead,
                    CellState.ElectronHead => CellState.ElectronTail,
                    CellState.ElectronTail => CellState.Conductor,
                    CellState.Conductor => CountHeads(current, x, y) is 1 or 2
                        ? CellState.ElectronHead
                        : CellState.Conductor,
                    _ => CellState.Dead,
                };
            }
        });
    }

    private static int CountHeads(Grid<CellState> grid, int x, int y)
    {
        int count = 0;
        foreach (var (dx, dy) in Neighborhood.Offsets)
        {
            if (grid[x + dx, y + dy] == CellState.ElectronHead) count++;
        }
        return count;
    }
}
