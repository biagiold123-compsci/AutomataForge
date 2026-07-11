namespace AutomataForge.Core.Neighborhoods;

/// <summary>
/// Strategy abstraction for "which surrounding cells count as neighbors".
/// Lets rules swap neighborhood shapes without duplicating traversal logic.
/// </summary>
public interface INeighborhood
{
    IReadOnlyList<(int Dx, int Dy)> Offsets { get; }
}
