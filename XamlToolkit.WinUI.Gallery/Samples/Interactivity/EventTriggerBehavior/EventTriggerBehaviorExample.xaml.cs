using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class EventTriggerBehaviorExample : UserControl
{
    public EventTriggerBehaviorExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((EventTriggerBehaviorExample)s).Bindings.StopTracking();
    }
}
