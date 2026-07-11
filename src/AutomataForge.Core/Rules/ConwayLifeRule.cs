using AutomataForge.Core.Neighborhoods;

namespace AutomataForge.Core.Rules;

/// <summary>The classic B3/S23 rule: a cell is born with exactly 3 neighbors, survives with 2 or 3.</summary>
[RuleMetadata("Conway's Game of Life")]
public sealed class ConwayLifeRule : ICellularAutomatonRule
{
    private static readonly MooreNeighborhood Neighborhood = new();

    public string Name => "Conway's Game of Life";
    public string Description => "B3/S23 - the original cellular automaton.";

    public IReadOnlyDictionary<CellState, RgbColor> Palette { get; } = new Dictionary<CellState, RgbColor>
    {
        [CellState.Dead] = new RgbColor(12, 12, 16),
        [CellState.Alive] = new RgbColor(240, 240, 235),
    };

    public void Initialize(Grid<CellState> grid)
    {
        var rng = new Random();
        foreach (var (x, y, _) in grid.Enumerate())
        {
            grid[x, y] = rng.NextDouble() < 0.25 ? CellState.Alive : CellState.Dead;
        }
    }

    public void Advance(Grid<CellState> current, Grid<CellState> next)
    {
        Parallel.For(0, current.Height, y =>
        {
            for (int x = 0; x < current.Width; x++)
            {
                int liveNeighbors = 0;
                foreach (var (dx, dy) in Neighborhood.Offsets)
                {
                    if (current[x + dx, y + dy] == CellState.Alive) liveNeighbors++;
                }

                bool alive = current[x, y] == CellState.Alive;
                next[x, y] = (alive, liveNeighbors) switch
                {
                    (true, 2) or (true, 3) => CellState.Alive,
                    (false, 3) => CellState.Alive,
                    _ => CellState.Dead,
                };
            }
        });
    }
}
