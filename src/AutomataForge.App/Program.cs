using System;

namespace AutomataForge.App;

/// <summary>
/// Explicit, visible application entry point. App.xaml is registered as a "Page" rather
/// than an "ApplicationDefinition" in the project file specifically so WPF does not
/// auto-generate a hidden Main() - this Program.cs is the one and only entry point.
/// </summary>
public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var application = new App();
        application.InitializeComponent();

        var mainWindow = new MainWindow();
        return application.Run(mainWindow);
    }
}
