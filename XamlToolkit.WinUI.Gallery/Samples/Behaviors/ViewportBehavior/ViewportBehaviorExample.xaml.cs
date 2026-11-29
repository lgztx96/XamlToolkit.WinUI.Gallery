using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class ViewportBehaviorExample : UserControl
{
    public ViewportBehaviorExample()
    {
        InitializeComponent();
        Unloaded += ViewportBehaviorExample_Unloaded;
    }

    private void ViewportBehaviorExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}
