using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Triggers;

public sealed partial class RegexStateTriggerExample : UserControl
{
    public RegexStateTriggerExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((RegexStateTriggerExample)s).Bindings.StopTracking();
    }
}
