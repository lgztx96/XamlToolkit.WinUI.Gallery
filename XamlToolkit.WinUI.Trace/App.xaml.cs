using Microsoft.UI.Xaml;
using XamlToolkit.WinUI.Trace.Diagnostics;

namespace XamlToolkit.WinUI.Trace.Trace;

public partial class App : Application
{
    private Window? _window;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new ToolkitTraceWindow();
        _window.Activate();
    }
}