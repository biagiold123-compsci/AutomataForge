namespace AutomataForge.Core.Neighborhoods;

/// <summary>The eight surrounding cells (including diagonals). Used by Life, Wireworld, Brian's Brain.</summary>
public sealed class MooreNeighborhood : INeighborhood
{
    public IReadOnlyList<(int Dx, int Dy)> Offsets { get; } = new (int Dx, int Dy)[]
    {
        (-1, -1), (0, -1), (1, -1),
        (-1,  0),          (1,  0),
        (-1,  1), (0,  1), (1,  1),
    };
}
