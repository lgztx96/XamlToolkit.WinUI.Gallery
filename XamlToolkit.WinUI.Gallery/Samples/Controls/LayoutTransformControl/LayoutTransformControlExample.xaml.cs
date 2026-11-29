using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("Angle", 0, -360, 360, 1, Title = nameof(RotateTransform.Angle))]
[SampleNumericOption("CustomScaleX", 1, 0.2, 3, 0.1, Title = nameof(ScaleTransform.ScaleX))]
[SampleNumericOption("CustomScaleY", 1, 0.2, 3, 0.1, Title = nameof(ScaleTransform.ScaleY))]
[SampleNumericOption("SkewX", 0, -60, 60, 1, Title = nameof(SkewTransform.AngleX))]
[SampleNumericOption("SkewY", 0, -60, 60, 1, Title = nameof(SkewTransform.AngleY))]
public sealed partial class LayoutTransformControlExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((LayoutTransformControlExample)s).Bindings.StopTracking();
    }
}
