namespace AutomataForge.Core;

/// <summary>
/// A fixed-size, toroidal (edges wrap around) two-dimensional grid of <typeparamref name="T"/>.
/// Backed by a single flat array for cache-friendly iteration and cheap cloning.
/// </summary>
public sealed class Grid<T>
{
    private readonly T[] _cells;

    public int Width { get; }
    public int Height { get; }

    public Grid(int width, int height)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

        Width = width;
        Height = height;
        _cells = new T[width * height];
    }

    /// <summary>
    /// Indexer with toroidal wraparound: coordinates outside [0, Width) / [0, Height)
    /// are wrapped rather than throwing, which keeps neighbor-counting code simple.
    /// </summary>
    public T this[int x, int y]
    {
        get => _cells[Index(x, y)];
        set => _cells[Index(x, y)] = value;
    }

    private int Index(int x, int y)
    {
        int wx = ((x % Width) + Width) % Width;
        int wy = ((y % Height) + Height) % Height;
        return wy * Width + wx;
    }

    public Grid<T> Clone()
    {
        var clone = new Grid<T>(Width, Height);
        Array.Copy(_cells, clone._cells, _cells.Length);
        return clone;
    }

    public void CopyFrom(Grid<T> other)
    {
        if (other.Width != Width || other.Height != Height)
            throw new ArgumentException("Source grid dimensions do not match this grid.", nameof(other));

        Array.Copy(other._cells, _cells, _cells.Length);
    }

    /// <summary>Enumerates every cell in row-major order without allocating per-cell.</summary>
    public IEnumerable<(int X, int Y, T Value)> Enumerate()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                yield return (x, y, _cells[y * Width + x]);
            }
        }
    }
}
