using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("ScaleX", 0.8, 0.1, 1.0, 0.05, Title = nameof(ConstrainedBox.ScaleX))]
[SampleNumericOption("ScaleY", 0.5, 0.1, 1.0, 0.05, Title = nameof(ConstrainedBox.ScaleY))]
public sealed partial class ConstrainedBoxScaleExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ConstrainedBoxScaleExample)s).Bindings.StopTracking();
    }
}
