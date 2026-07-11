using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;
using AutomataForge.App.Rendering;
using AutomataForge.Core;
using AutomataForge.Core.History;
using AutomataForge.Core.Persistence;
using AutomataForge.Core.Rules;
using AutomataForge.Core.Statistics;

namespace AutomataForge.App.ViewModels;

public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private const int GridWidth = 160;
    private const int GridHeight = 100;

    private readonly DispatcherTimer _timer = new();
    private readonly HistoryManager _history = new();

    private SimulationEngine _engine;
    private bool _isRunning;
    private double _stepsPerSecond = 10;
    private string _statusMessage = "Ready.";
    private long _generation;
    private int _liveCellCount;
    private double _entropy;
    private ICellularAutomatonRule _selectedRule;

    public ObservableCollection<ICellularAutomatonRule> AvailableRules { get; }

    public GridRenderer Renderer { get; }

    public ICellularAutomatonRule SelectedRule
    {
        get => _selectedRule;
        set
        {
            if (!SetField(ref _selectedRule, value)) return;
            Pause();
            _engine.SwitchRule(value);
            RefreshFromEngine();
        }
    }

    public bool IsRunning
    {
        get => _isRunning;
        private set => SetField(ref _isRunning, value);
    }

    public double StepsPerSecond
    {
        get => _stepsPerSecond;
        set
        {
            if (!SetField(ref _stepsPerSecond, Math.Clamp(value, 0.5, 60))) return;
            _timer.Interval = TimeSpan.FromSeconds(1.0 / _stepsPerSecond);
        }
    }

    public long Generation
    {
        get => _generation;
        private set => SetField(ref _generation, value);
    }

    public int LiveCellCount
    {
        get => _liveCellCount;
        private set => SetField(ref _liveCellCount, value);
    }

    public double Entropy
    {
        get => _entropy;
        private set => SetField(ref _entropy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetField(ref _statusMessage, value);
    }

    public ICommand PlayPauseCommand { get; }
    public ICommand StepCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand UndoCommand { get; }
    public ICommand RedoCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand LoadCommand { get; }

    public MainViewModel()
    {
        AvailableRules = new ObservableCollection<ICellularAutomatonRule>(RuleRegistry.DiscoverRules());
        _selectedRule = AvailableRules.FirstOrDefault(r => r.Name == "Conway's Game of Life")
                         ?? AvailableRules.First();

        _engine = new SimulationEngine(GridWidth, GridHeight, _selectedRule);
        Renderer = new GridRenderer(GridWidth, GridHeight);

        _timer.Tick += (_, _) => Advance();
        StepsPerSecond = _stepsPerSecond;

        PlayPauseCommand = new RelayCommand(TogglePlay);
        StepCommand = new RelayCommand(() => { Pause(); Advance(); });
        ResetCommand = new RelayCommand(() =>
        {
            Pause();
            _engine.Reset();
            RefreshFromEngine();
            StatusMessage = "Simulation reset.";
        });
        ClearCommand = new RelayCommand(() =>
        {
            Pause();
            _history.Push(_engine.CurrentGrid);
            _engine.Clear();
            RefreshFromEngine();
            StatusMessage = "Grid cleared.";
        });
        UndoCommand = new RelayCommand(
            () => { _history.Undo(_engine.CurrentGrid); RefreshFromEngine(); },
            () => _history.CanUndo);
        RedoCommand = new RelayCommand(
            () => { _history.Redo(_engine.CurrentGrid); RefreshFromEngine(); },
            () => _history.CanRedo);
        SaveCommand = new RelayCommand(Save);
        LoadCommand = new RelayCommand(Load);

        RefreshFromEngine();
    }

    /// <summary>Called by the view's mouse handler with grid coordinates the user clicked/dragged over.</summary>
    public void ToggleCell(int x, int y)
    {
        if (x < 0 || x >= GridWidth || y < 0 || y >= GridHeight) return;

        _history.Push(_engine.CurrentGrid);
        _engine[x, y] = _engine[x, y] == CellState.Dead ? CellState.Alive : CellState.Dead;
        RefreshFromEngine();
    }

    private void TogglePlay()
    {
        if (IsRunning) Pause();
        else Play();
    }

    private void Play()
    {
        IsRunning = true;
        _timer.Start();
        StatusMessage = $"Running {SelectedRule.Name} at {StepsPerSecond:0.#} gen/s.";
    }

    private void Pause()
    {
        IsRunning = false;
        _timer.Stop();
        if (StatusMessage.StartsWith("Running", StringComparison.Ordinal))
        {
            StatusMessage = "Paused.";
        }
    }

    private void Advance()
    {
        _engine.Step();
        RefreshFromEngine();
    }

    private void RefreshFromEngine()
    {
        Renderer.Render(_engine.CurrentGrid, SelectedRule.Palette);

        var counts = PopulationStatistics.CountStates(_engine.CurrentGrid);
        LiveCellCount = counts.Where(kv => kv.Key != CellState.Dead).Sum(kv => kv.Value);
        Entropy = PopulationStatistics.ShannonEntropy(_engine.CurrentGrid);
        Generation = _engine.Generation;
    }

    private void Save()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Automata Forge Save (*.afrg)|*.afrg",
            DefaultExt = ".afrg",
        };
        if (dialog.ShowDialog() != true) return;

        SimulationSerializer.Save(dialog.FileName, _engine);
        StatusMessage = $"Saved to {dialog.FileName}.";
    }

    private void Load()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Automata Forge Save (*.afrg)|*.afrg",
        };
        if (dialog.ShowDialog() != true) return;

        Pause();
        var catalog = AvailableRules.ToDictionary(r => r.Name);

        _engine = SimulationSerializer.Load(dialog.FileName, catalog);
        _selectedRule = AvailableRules.First(r => r.Name == _engine.Rule.Name);
        OnPropertyChanged(nameof(SelectedRule));

        RefreshFromEngine();
        StatusMessage = $"Loaded {dialog.FileName}.";
    }

    public void Dispose() => _timer.Stop();
}
