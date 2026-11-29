using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class ColorEffectAnimationExample : UserControl
{
    public ColorEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ColorEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        ColorAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        ColorAnimation.Stop();
    }
}
