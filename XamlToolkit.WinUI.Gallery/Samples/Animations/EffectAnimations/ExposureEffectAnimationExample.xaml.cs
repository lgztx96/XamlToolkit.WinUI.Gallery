using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class ExposureEffectAnimationExample : UserControl
{
    public ExposureEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ExposureEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        ExposureAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        ExposureAnimation.Stop();
    }
}
