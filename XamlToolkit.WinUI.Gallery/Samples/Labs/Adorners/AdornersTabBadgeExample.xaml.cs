using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsAdornerVisible", true, Title = nameof(InfoBadge.Visibility))]
[SampleNumericOption("BadgeValue", 3, 1, 5, 1, Title = nameof(InfoBadge.Value))]
public sealed partial class AdornersTabBadgeExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Loaded += AdornersTabBadgeExample_Loaded;
        Unloaded += AdornersTabBadgeExample_Unloaded;
    }

    private void AdornersTabBadgeExample_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        tabView.TabCloseRequested += TabView_TabCloseRequested;
    }

    private void AdornersTabBadgeExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        tabView.TabCloseRequested -= TabView_TabCloseRequested;
        Bindings.StopTracking();
        tabView.TabItems.Clear();
    }

    private void TabView_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
    {
        sender.TabItems.Remove(args.Tab);
    }
}
