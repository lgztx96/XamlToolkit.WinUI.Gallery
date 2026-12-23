using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class InputTriggersExample : UserControl
{
    public InputTriggersExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((InputTriggersExample)s).Bindings.StopTracking();
    }
}
