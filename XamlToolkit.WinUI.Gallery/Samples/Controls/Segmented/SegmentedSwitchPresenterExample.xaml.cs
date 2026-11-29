using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SegmentedSwitchPresenterExample : UserControl
{
    public SegmentedSwitchPresenterExample()
    {
        InitializeComponent();
        Unloaded += SegmentedSwitchPresenterExample_Unloaded;
    }

    private void SegmentedSwitchPresenterExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}
