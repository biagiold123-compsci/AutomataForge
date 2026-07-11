# Automata Forge

An interactive cellular-automaton laboratory built as a WPF desktop application in C# / .NET 8.
Run several classic automata — Conway's Game of Life, Wireworld, Brian's Brain, and the
agent-based Langton's Ant — on a shared toroidal grid, painting cells live with the mouse,
scrubbing simulation speed, undoing mistakes, and saving/loading simulations to disk.

This is **not** a console/REPL program: everything happens through direct manipulation of a
real-time rendered canvas.

## Why this project

It was built specifically to demonstrate a range of intermediate-to-advanced C# techniques in
one coherent, working application rather than as isolated snippets:

| Technique | Where |
|---|---|
| Generics | `Grid<T>` — a single toroidal grid type backs every rule's state |
| Strategy pattern | `ICellularAutomatonRule` — each automaton is a swappable strategy |
| Reflection-based plugin discovery | `RuleRegistry.DiscoverRules()` scans the assembly for rule classes — no manual registration |
| Memento pattern | `HistoryManager` — RLE-compressed undo/redo snapshots |
| Custom binary serialization | `SimulationSerializer` — hand-rolled `.afrg` file format, bit-packed with `BitArray` + JSON metadata via `System.Text.Json` |
| Data-parallelism | `Parallel.For` row-partitioning in each rule's `Advance` method |
| LINQ | `PopulationStatistics` — live population counts and Shannon entropy |
| MVVM | `MainViewModel` / `RelayCommand` / `ViewModelBase`, zero code-behind logic beyond mouse→grid mapping |
| High-performance rendering | `GridRenderer` writes raw BGRA32 bytes into a `WriteableBitmap` instead of one WPF element per cell |
| Explicit entry point | `Program.cs` — `App.xaml` is intentionally demoted to a `Page` so the real `Main` is visible and readable, not hidden in generated code |

## Project layout

```
AutomataForge.sln
src/
  AutomataForge.Core/        Framework-agnostic simulation engine (no UI references)
    Grid.cs
    CellState.cs
    RgbColor.cs
    SimulationEngine.cs
    Neighborhoods/
    Rules/                   ConwayLifeRule, WireworldRule, BriansBrainRule, LangtonsAntRule, RuleRegistry
    History/                 HistoryManager (undo/redo)
    Persistence/              SimulationSerializer (.afrg save format)
    Statistics/               PopulationStatistics
  AutomataForge.App/          WPF UI
    Program.cs                 <-- entry point
    App.xaml / App.xaml.cs
    MainWindow.xaml / .xaml.cs
    ViewModels/
    Rendering/GridRenderer.cs
tests/
  AutomataForge.Tests/        xUnit tests for Grid, ConwayLifeRule, HistoryManager
```

## Using the app

- **Rule dropdown** — switch between automata; switching re-seeds the grid.
- **Play / Pause, Step, Reset, Clear** — standard simulation transport controls.
- **Speed slider** — 0.5 to 60 generations/second.
- **Undo / Redo** — every manual cell edit and Clear is checkpointed.
- **Save... / Load...** — writes/reads a compact `.afrg` binary file (metadata + bit-packed grid).
- **Mouse on canvas** — click or drag to toggle cells. Wireworld starts on a blank grid
  specifically so you can hand-draw a circuit (conductor paths) before injecting an electron.

## Building and running

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/) on Windows (the app project targets
`net8.0-windows` because WPF is Windows-only).

```bash
dotnet build
dotnet run --project src/AutomataForge.App
```

Run the tests with:

```bash
dotnet test
```

> **Note:** this project was authored in a sandboxed Linux environment without network access
> to NuGet or the .NET SDK, so it could not be compiled or run here before delivery. The code
> was written carefully against known-correct .NET 8 / WPF / xUnit APIs, but you should do a
> first `dotnet build` yourself before relying on it, and file/fix any typos you hit.

## Extending it

Adding a new automaton requires touching exactly one file: create a new class in
`src/AutomataForge.Core/Rules/` implementing `ICellularAutomatonRule` (and, optionally, tag it
with `[RuleMetadata]`). `RuleRegistry` finds it via reflection at startup and it appears in the
UI's rule dropdown automatically.
