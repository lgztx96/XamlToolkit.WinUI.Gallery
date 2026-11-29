using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class SaturationEffectAnimationExample : UserControl
{
    public SaturationEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SaturationEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        SaturationAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        SaturationAnimation.Stop();
    }
}
