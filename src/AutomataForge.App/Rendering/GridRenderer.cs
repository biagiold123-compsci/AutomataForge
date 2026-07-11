using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AutomataForge.Core;

namespace AutomataForge.App.Rendering;

/// <summary>
/// Renders a <see cref="Grid{T}"/> of <see cref="CellState"/> directly into a <see cref="WriteableBitmap"/>.
/// One WPF element per cell would fall over well before a 160x100 grid; writing raw BGRA32 bytes
/// keeps every generation's redraw at a single, cheap bitmap flush.
/// </summary>
public sealed class GridRenderer
{
    private readonly int _width;
    private readonly int _height;
    private readonly byte[] _pixelBuffer;

    public WriteableBitmap Bitmap { get; }

    public GridRenderer(int width, int height)
    {
        _width = width;
        _height = height;
        Bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
        _pixelBuffer = new byte[width * height * 4];
    }

    public void Render(Grid<CellState> grid, IReadOnlyDictionary<CellState, RgbColor> palette)
    {
        foreach (var (x, y, value) in grid.Enumerate())
        {
            var color = palette.TryGetValue(value, out var c) ? c : new RgbColor(255, 0, 255);
            int offset = (y * _width + x) * 4;
            _pixelBuffer[offset + 0] = color.B;
            _pixelBuffer[offset + 1] = color.G;
            _pixelBuffer[offset + 2] = color.R;
            _pixelBuffer[offset + 3] = 255;
        }

        Bitmap.WritePixels(new Int32Rect(0, 0, _width, _height), _pixelBuffer, _width * 4, 0);
    }
}
