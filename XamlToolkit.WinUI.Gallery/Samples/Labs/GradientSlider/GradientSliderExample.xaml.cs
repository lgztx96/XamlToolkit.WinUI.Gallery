using Microsoft.UI.Xaml.Controls;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("CanAddStops", true, Title = nameof(GradientSlider.IsAddStopsEnabled))]
public sealed partial class GradientSliderExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((GradientSliderExample)s).Bindings.StopTracking();
    }
}
