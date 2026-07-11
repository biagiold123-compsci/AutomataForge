namespace AutomataForge.Core.History;

/// <summary>
/// Memento-pattern undo/redo stack. Snapshots are run-length encoded before storage since
/// cellular automaton grids are typically large runs of the same state (mostly-dead grids,
/// solid conductor blocks, etc.), which keeps a deep history cheap to keep around.
/// </summary>
public sealed class HistoryManager
{
    private readonly int _capacity;
    private readonly LinkedList<byte[]> _undoStack = new();
    private readonly LinkedList<byte[]> _redoStack = new();

    public HistoryManager(int capacity = 200) => _capacity = capacity;

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    /// <summary>Call before mutating the grid to record the state that mutation should undo to.</summary>
    public void Push(Grid<CellState> grid)
    {
        _undoStack.AddLast(Compress(grid));
        while (_undoStack.Count > _capacity)
        {
            _undoStack.RemoveFirst();
        }
        _redoStack.Clear();
    }

    public void Undo(Grid<CellState> grid)
    {
        if (!CanUndo) return;

        var snapshot = _undoStack.Last!.Value;
        _undoStack.RemoveLast();
        _redoStack.AddLast(Compress(grid));
        Decompress(snapshot, grid);
    }

    public void Redo(Grid<CellState> grid)
    {
        if (!CanRedo) return;

        var snapshot = _redoStack.Last!.Value;
        _redoStack.RemoveLast();
        _undoStack.AddLast(Compress(grid));
        Decompress(snapshot, grid);
    }

    private static byte[] Compress(Grid<CellState> grid)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write(grid.Width);
        writer.Write(grid.Height);

        byte? currentRunValue = null;
        int runLength = 0;

        foreach (var (_, _, value) in grid.Enumerate())
        {
            byte b = (byte)value;

            if (currentRunValue is null)
            {
                currentRunValue = b;
                runLength = 1;
            }
            else if (b == currentRunValue && runLength < byte.MaxValue)
            {
                runLength++;
            }
            else
            {
                writer.Write(currentRunValue.Value);
                writer.Write((byte)runLength);
                currentRunValue = b;
                runLength = 1;
            }
        }

        if (currentRunValue is not null)
        {
            writer.Write(currentRunValue.Value);
            writer.Write((byte)runLength);
        }

        return stream.ToArray();
    }

    private static void Decompress(byte[] data, Grid<CellState> grid)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);

        int width = reader.ReadInt32();
        int height = reader.ReadInt32();

        if (width != grid.Width || height != grid.Height)
            throw new InvalidOperationException("Snapshot dimensions do not match the active grid.");

        int x = 0, y = 0;
        while (stream.Position < stream.Length)
        {
            byte value = reader.ReadByte();
            byte runLength = reader.ReadByte();

            for (int i = 0; i < runLength; i++)
            {
                grid[x, y] = (CellState)value;
                x++;
                if (x == width)
                {
                    x = 0;
                    y++;
                }
            }
        }
    }
}
