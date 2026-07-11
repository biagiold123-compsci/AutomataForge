namespace AutomataForge.Core.Neighborhoods;

/// <summary>The four orthogonally adjacent cells (no diagonals).</summary>
public sealed class VonNeumannNeighborhood : INeighborhood
{
    public IReadOnlyList<(int Dx, int Dy)> Offsets { get; } = new (int Dx, int Dy)[]
    {
                (0, -1),
        (-1, 0),        (1, 0),
                (0, 1),
    };
}
