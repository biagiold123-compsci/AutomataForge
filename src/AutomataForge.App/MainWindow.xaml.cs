using System.Windows;
using System.Windows.Input;
using AutomataForge.App.ViewModels;

namespace AutomataForge.App;

public partial class MainWindow : Window
{
    private bool _isPainting;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext;

    private void SimulationImage_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _isPainting = true;
        PaintAt(e.GetPosition(SimulationImage));
    }

    private void SimulationImage_MouseMove(object sender, MouseEventArgs e)
    {
        if (_isPainting && e.LeftButton == MouseButtonState.Pressed)
        {
            PaintAt(e.GetPosition(SimulationImage));
        }
    }

    protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
    {
        _isPainting = false;
        base.OnPreviewMouseUp(e);
    }

    private void PaintAt(Point position)
    {
        if (SimulationImage.ActualWidth <= 0 || SimulationImage.ActualHeight <= 0) return;

        var bitmap = ViewModel.Renderer.Bitmap;
        int x = (int)(position.X / SimulationImage.ActualWidth * bitmap.PixelWidth);
        int y = (int)(position.Y / SimulationImage.ActualHeight * bitmap.PixelHeight);
        ViewModel.ToggleCell(x, y);
    }
}
