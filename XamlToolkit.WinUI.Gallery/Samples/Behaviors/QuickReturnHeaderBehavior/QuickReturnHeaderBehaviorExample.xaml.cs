using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class QuickReturnHeaderBehaviorExample : UserControl
{
    public QuickReturnHeaderBehaviorExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((QuickReturnHeaderBehaviorExample)s).Bindings?.StopTracking();
    }
}
