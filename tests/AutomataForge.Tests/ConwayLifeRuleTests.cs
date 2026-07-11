using AutomataForge.Core;
using AutomataForge.Core.Rules;
using Xunit;

namespace AutomataForge.Tests;

public class ConwayLifeRuleTests
{
    [Fact]
    public void Blinker_OscillatesFromVerticalToHorizontal()
    {
        var rule = new ConwayLifeRule();
        var current = new Grid<CellState>(5, 5);
        var next = new Grid<CellState>(5, 5);

        foreach (var (x, y, _) in current.Enumerate())
        {
            current[x, y] = CellState.Dead;
        }

        // Vertical blinker centered at (2,2).
        current[2, 1] = CellState.Alive;
        current[2, 2] = CellState.Alive;
        current[2, 3] = CellState.Alive;

        rule.Advance(current, next);

        Assert.Equal(CellState.Alive, next[1, 2]);
        Assert.Equal(CellState.Alive, next[2, 2]);
        Assert.Equal(CellState.Alive, next[3, 2]);
        Assert.Equal(CellState.Dead, next[2, 1]);
        Assert.Equal(CellState.Dead, next[2, 3]);
    }

    [Fact]
    public void LonelyCell_Dies()
    {
        var rule = new ConwayLifeRule();
        var current = new Grid<CellState>(3, 3);
        var next = new Grid<CellState>(3, 3);

        foreach (var (x, y, _) in current.Enumerate())
        {
            current[x, y] = CellState.Dead;
        }
        current[1, 1] = CellState.Alive;

        rule.Advance(current, next);

        Assert.Equal(CellState.Dead, next[1, 1]);
    }
}
