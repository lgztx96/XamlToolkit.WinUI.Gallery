using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class ShadowAnimationsExample : UserControl
{
    public ShadowAnimationsExample()
    {
        InitializeComponent();
        Unloaded += ShadowAnimationsExample_Unloaded;
    }

    void ShadowAnimationsExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Bindings.StopTracking();
    }
}
