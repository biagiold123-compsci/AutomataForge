namespace AutomataForge.Core;

/// <summary>
/// Union of every state any supported rule needs. Not every rule uses every value
/// (e.g. Conway's Life only uses Dead/Alive) but sharing one enum lets the grid,
/// renderer, and serializer stay generic across rules.
/// </summary>
public enum CellState : byte
{
    Dead = 0,
    Alive = 1,
    Conductor = 2,
    ElectronHead = 3,
    ElectronTail = 4,
    Dying = 5,
}
