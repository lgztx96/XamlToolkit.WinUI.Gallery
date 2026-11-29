using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SwitchPresenterLayoutExample : UserControl
{
    public SwitchPresenterLayoutExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SwitchPresenterLayoutExample)s).Bindings.StopTracking();
    }
}
