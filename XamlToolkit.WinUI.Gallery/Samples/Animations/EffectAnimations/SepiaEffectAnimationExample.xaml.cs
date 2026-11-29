using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class SepiaEffectAnimationExample : UserControl
{
    public SepiaEffectAnimationExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SepiaEffectAnimationExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        SepiaAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        SepiaAnimation.Stop();
    }
}
