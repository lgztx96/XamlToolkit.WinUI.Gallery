using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class StartAnimationActivityExample : UserControl
{
    public StartAnimationActivityExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((StartAnimationActivityExample)s).Bindings.StopTracking();
    }
}
