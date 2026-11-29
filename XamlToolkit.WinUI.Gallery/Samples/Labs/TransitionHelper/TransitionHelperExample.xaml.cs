using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class TransitionHelperExample : UserControl
{
    public TransitionHelperExample()
    {
        InitializeComponent();
        Unloaded += TransitionHelperExample_Unloaded;
    }

    private void TransitionHelperExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}
