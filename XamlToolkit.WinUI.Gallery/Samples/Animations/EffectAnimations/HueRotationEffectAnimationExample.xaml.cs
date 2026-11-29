using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class HueRotationEffectAnimationExample : UserControl
{
    public HueRotationEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((HueRotationEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        HueRotationAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        HueRotationAnimation.Stop();
    }
}
