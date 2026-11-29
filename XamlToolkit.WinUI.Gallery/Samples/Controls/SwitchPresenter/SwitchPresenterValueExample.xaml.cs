using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SwitchPresenterValueExample : UserControl
{
    public SwitchPresenterValueExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SwitchPresenterValueExample)s).Bindings.StopTracking();
    }
}
