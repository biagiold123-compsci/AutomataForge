using AutomataForge.Core;
using Xunit;

namespace AutomataForge.Tests;

public class GridTests
{
    [Fact]
    public void Indexer_WrapsAroundToroidally()
    {
        var grid = new Grid<int>(4, 4);
        grid[0, 0] = 42;

        Assert.Equal(42, grid[4, 4]);
        Assert.Equal(42, grid[-4, -4]);
        Assert.Equal(42, grid[8, -8]);
    }

    [Fact]
    public void Clone_ProducesIndependentCopy()
    {
        var grid = new Grid<int>(3, 3);
        grid[1, 1] = 7;

        var clone = grid.Clone();
        clone[1, 1] = 99;

        Assert.Equal(7, grid[1, 1]);
        Assert.Equal(99, clone[1, 1]);
    }

    [Fact]
    public void CopyFrom_ThrowsOnDimensionMismatch()
    {
        var a = new Grid<int>(3, 3);
        var b = new Grid<int>(4, 4);

        Assert.Throws<ArgumentException>(() => a.CopyFrom(b));
    }

    [Fact]
    public void Enumerate_VisitsEveryCellExactlyOnce()
    {
        var grid = new Grid<int>(5, 4);
        var visited = grid.Enumerate().Select(c => (c.X, c.Y)).ToList();

        Assert.Equal(20, visited.Count);
        Assert.Equal(20, visited.Distinct().Count());
    }
}
