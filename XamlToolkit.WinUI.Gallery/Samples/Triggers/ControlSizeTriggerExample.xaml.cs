using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Triggers;

public sealed partial class ControlSizeTriggerExample : UserControl
{
    public ControlSizeTriggerExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ControlSizeTriggerExample)s).Bindings.StopTracking();
    }
}
