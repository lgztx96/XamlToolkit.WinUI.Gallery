using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations;

public sealed partial class EffectAnimationsExample : UserControl
{
    public EffectAnimationsExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((EffectAnimationsExample)s).Bindings.StopTracking();
    }

    private void OnStartClick(object sender, RoutedEventArgs e)
    {
        ClipAnimation.Start();
    }

    private void OnStopClick(object sender, RoutedEventArgs e)
    {
        ClipAnimation.Stop();
    }
}
