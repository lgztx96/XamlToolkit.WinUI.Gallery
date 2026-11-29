using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class FocusBehaviorButtonExample : UserControl
{
    public FocusBehaviorButtonExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((FocusBehaviorButtonExample)s).Bindings.StopTracking();
    }
}
