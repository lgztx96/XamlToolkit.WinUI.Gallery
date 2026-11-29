using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class DataTriggerBehaviorExample : UserControl
{
    public DataTriggerBehaviorExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((DataTriggerBehaviorExample)s).Bindings.StopTracking();
    }
}
