using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class FadeHeaderBehaviorExample : UserControl
{
    public FadeHeaderBehaviorExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((FadeHeaderBehaviorExample)s).Bindings?.StopTracking();
    }
}
