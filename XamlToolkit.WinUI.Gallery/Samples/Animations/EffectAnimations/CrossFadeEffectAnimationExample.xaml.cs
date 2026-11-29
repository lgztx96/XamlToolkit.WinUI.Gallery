using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class CrossFadeEffectAnimationExample : UserControl
{
    public CrossFadeEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((CrossFadeEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        CrossFadeAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        CrossFadeAnimation.Stop();
    }
}
