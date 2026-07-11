namespace AutomataForge.Core.Statistics;

/// <summary>Read-only analytics over a grid snapshot, used to drive the live stats bar in the UI.</summary>
public static class PopulationStatistics
{
    public static IReadOnlyDictionary<CellState, int> CountStates(Grid<CellState> grid) =>
        grid.Enumerate()
            .GroupBy(cell => cell.Value)
            .ToDictionary(g => g.Key, g => g.Count());

    /// <summary>Shannon entropy (bits) of the state distribution - a rough "how chaotic is this grid" measure.</summary>
    public static double ShannonEntropy(Grid<CellState> grid)
    {
        int total = grid.Width * grid.Height;
        var counts = CountStates(grid);

        return -counts.Values
            .Select(count => (double)count / total)
            .Where(p => p > 0)
            .Sum(p => p * Math.Log2(p));
    }
}
