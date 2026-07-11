namespace AutomataForge.Core.Rules;

/// <summary>
/// Langton's Ant: not a pure per-cell automaton but a single agent that walks the grid,
/// flipping the color of each cell it visits and turning based on that color. Included to
/// show the same <see cref="ICellularAutomatonRule"/> abstraction can host agent-based
/// systems, not just neighbor-counting ones.
/// </summary>
[RuleMetadata("Langton's Ant")]
public sealed class LangtonsAntRule : ICellularAutomatonRule
{
    private enum Direction { Up, Right, Down, Left }

    private int _antX;
    private int _antY;
    private Direction _direction = Direction.Up;

    public string Name => "Langton's Ant";
    public string Description => "A single simple agent whose local rules produce emergent, road-building complexity.";

    public IReadOnlyDictionary<CellState, RgbColor> Palette { get; } = new Dictionary<CellState, RgbColor>
    {
        [CellState.Dead] = new RgbColor(248, 248, 242),
        [CellState.Alive] = new RgbColor(24, 24, 28),
    };

    public void Initialize(Grid<CellState> grid)
    {
        foreach (var (x, y, _) in grid.Enumerate())
        {
            grid[x, y] = CellState.Dead;
        }

        _antX = grid.Width / 2;
        _antY = grid.Height / 2;
        _direction = Direction.Up;
    }

    public void Advance(Grid<CellState> current, Grid<CellState> next)
    {
        // This rule owns its own mutation instead of a per-cell next-state computation:
        // copy the baseline forward, then apply the single cell change the ant makes.
        next.CopyFrom(current);

        bool onWhite = current[_antX, _antY] == CellState.Dead;
        _direction = onWhite ? TurnRight(_direction) : TurnLeft(_direction);
        next[_antX, _antY] = onWhite ? CellState.Alive : CellState.Dead;

        (_antX, _antY) = Move(_antX, _antY, _direction, current.Width, current.Height);
    }

    private static Direction TurnRight(Direction d) => (Direction)(((int)d + 1) % 4);

    private static Direction TurnLeft(Direction d) => (Direction)(((int)d + 3) % 4);

    private static (int X, int Y) Move(int x, int y, Direction d, int width, int height)
    {
        (int dx, int dy) = d switch
        {
            Direction.Up => (0, -1),
            Direction.Right => (1, 0),
            Direction.Down => (0, 1),
            Direction.Left => (-1, 0),
            _ => (0, 0),
        };

        int nx = ((x + dx) % width + width) % width;
        int ny = ((y + dy) % height + height) % height;
        return (nx, ny);
    }
}
