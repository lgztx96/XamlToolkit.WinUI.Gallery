using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Triggers;

public sealed partial class IsEqualStateTriggerExample : UserControl
{
    public IsEqualStateTriggerExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((IsEqualStateTriggerExample)s).Bindings.StopTracking();
    }
}
