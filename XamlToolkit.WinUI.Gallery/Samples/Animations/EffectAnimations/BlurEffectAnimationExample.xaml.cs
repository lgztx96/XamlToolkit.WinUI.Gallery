using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class BlurEffectAnimationExample : UserControl
{
    public BlurEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((BlurEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        BlurAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        BlurAnimation.Stop();
    }
}
