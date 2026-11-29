using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class StickyHeaderItemsControlExample : UserControl
{
    public StickyHeaderItemsControlExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((StickyHeaderItemsControlExample)s).Bindings?.StopTracking();
    }
}
