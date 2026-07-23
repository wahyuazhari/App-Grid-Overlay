using System.Windows;

namespace GridOverlay;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        MainWindow = new OverlayWindow();
        MainWindow.Show();
    }
}
