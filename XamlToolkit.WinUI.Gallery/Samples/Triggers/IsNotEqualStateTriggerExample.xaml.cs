using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Triggers;

public sealed partial class IsNotEqualStateTriggerExample : UserControl
{
    public IsNotEqualStateTriggerExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((IsNotEqualStateTriggerExample)s).Bindings.StopTracking();
    }
}
