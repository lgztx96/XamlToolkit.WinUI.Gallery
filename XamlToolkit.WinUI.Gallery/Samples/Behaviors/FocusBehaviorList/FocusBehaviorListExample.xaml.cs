using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class FocusBehaviorListExample : UserControl
{
    public FocusBehaviorListExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((FocusBehaviorListExample)s).Bindings.StopTracking();
    }
}
