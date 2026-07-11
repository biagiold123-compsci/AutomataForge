using AutomataForge.Core;
using AutomataForge.Core.History;
using Xunit;

namespace AutomataForge.Tests;

public class HistoryManagerTests
{
    [Fact]
    public void UndoRedo_RestoresPreviousAndNextState()
    {
        var history = new HistoryManager();
        var grid = new Grid<CellState>(3, 3);
        foreach (var (x, y, _) in grid.Enumerate())
        {
            grid[x, y] = CellState.Dead;
        }

        history.Push(grid);
        grid[1, 1] = CellState.Alive;

        history.Undo(grid);
        Assert.Equal(CellState.Dead, grid[1, 1]);

        history.Redo(grid);
        Assert.Equal(CellState.Alive, grid[1, 1]);
    }

    [Fact]
    public void Undo_WithEmptyHistory_IsNoOp()
    {
        var history = new HistoryManager();
        var grid = new Grid<CellState>(2, 2);

        Assert.False(history.CanUndo);
        history.Undo(grid); // should not throw
    }

    [Fact]
    public void Push_ClearsRedoStack()
    {
        var history = new HistoryManager();
        var grid = new Grid<CellState>(2, 2);

        history.Push(grid);
        grid[0, 0] = CellState.Alive;
        history.Undo(grid);
        Assert.True(history.CanRedo);

        history.Push(grid);
        Assert.False(history.CanRedo);
    }
}
